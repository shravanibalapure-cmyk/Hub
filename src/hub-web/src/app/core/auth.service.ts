import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, catchError, finalize, firstValueFrom, map, of, share, tap, throwError } from 'rxjs';
import { AuthResponse, GlobalRole, Session, User } from './auth.models';
import { DUMMY_AUTH, DUMMY_USER } from './dummy-auth';

const STORAGE_KEY = 'hub.auth';

/**
 * Holds the signed-in user and tokens. Tokens live in localStorage so a reload keeps the session;
 * the short-lived access token is refreshed through the (rotating) refresh token.
 */
@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly dummy = inject(DUMMY_AUTH);

  private readonly session = signal<Session | null>(this.readStorage());
  private refreshInFlight: Observable<string> | null = null;

  readonly user = signal<User | null>(null);
  readonly isAuthenticated = computed(() => this.user() !== null);
  readonly role = computed<GlobalRole | null>(() => this.user()?.globalRole ?? null);
  readonly isAdmin = computed(() => this.role() === 'Admin');

  accessToken(): string | null {
    return this.session()?.accessToken ?? null;
  }

  login(email: string, password: string): Observable<User> {
    if (this.dummy) {
      this.user.set(DUMMY_USER);
      return of(DUMMY_USER);
    }
    return this.http
      .post<AuthResponse>('/api/v1/auth/login', { email, password })
      .pipe(
        tap((r) => this.startSession(r)),
        map((r) => r.user),
      );
  }

  /** Exchanges the refresh token for new tokens. Concurrent callers share one request (tokens rotate). */
  refresh(): Observable<string> {
    const refreshToken = this.session()?.refreshToken;
    if (!refreshToken) return throwError(() => new Error('No refresh token'));

    this.refreshInFlight ??= this.http.post<AuthResponse>('/api/v1/auth/refresh', { refreshToken }).pipe(
      tap((r) => this.startSession(r)),
      map((r) => r.accessToken),
      finalize(() => (this.refreshInFlight = null)),
      share(),
    );
    return this.refreshInFlight;
  }

  /** Clears the session. Pass `redirect: false` when the caller navigates itself. */
  logout(redirect = true): void {
    this.session.set(null);
    this.user.set(null);
    this.writeStorage(null);
    if (redirect) void this.router.navigate(['/login']);
  }

  /** App-start: if a session was stored, load the profile (the interceptor refreshes an expired token). */
  restore(): Promise<void> {
    if (this.dummy) {
      this.user.set(DUMMY_USER);
      return Promise.resolve();
    }
    if (!this.session()) return Promise.resolve();
    return firstValueFrom(
      this.http.get<User>('/api/v1/auth/me').pipe(
        tap((u) => this.user.set(u)),
        map(() => undefined),
        catchError(() => {
          this.logout(false);
          return of(undefined);
        }),
      ),
    );
  }

  private startSession(r: AuthResponse): void {
    const session = { accessToken: r.accessToken, refreshToken: r.refreshToken };
    this.session.set(session);
    this.user.set(r.user);
    this.writeStorage(session);
  }

  private readStorage(): Session | null {
    try {
      const raw = localStorage.getItem(STORAGE_KEY);
      return raw ? (JSON.parse(raw) as Session) : null;
    } catch {
      return null;
    }
  }

  private writeStorage(session: Session | null): void {
    try {
      if (session) localStorage.setItem(STORAGE_KEY, JSON.stringify(session));
      else localStorage.removeItem(STORAGE_KEY);
    } catch {
      /* storage unavailable: the session just won't survive a reload */
    }
  }
}
