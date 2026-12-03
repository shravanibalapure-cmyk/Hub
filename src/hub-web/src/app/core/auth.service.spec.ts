import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { AuthResponse, User } from './auth.models';
import { AuthService } from './auth.service';
import { DUMMY_AUTH } from './dummy-auth';

const admin: User = {
  id: '1',
  email: 'admin@example.com',
  displayName: 'Admin',
  globalRole: 'Admin',
  isActive: true,
  createdAtUtc: '2026-01-01T00:00:00Z',
};

const response = (accessToken = 'access-1', refreshToken = 'refresh-1', user = admin): AuthResponse => ({
  accessToken,
  refreshToken,
  accessTokenExpiresAtUtc: '2026-01-01T00:15:00Z',
  user,
});

describe('AuthService', () => {
  let http: HttpTestingController;

  const setup = () => {
    TestBed.configureTestingModule({
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting(), { provide: DUMMY_AUTH, useValue: false }],
    });
    http = TestBed.inject(HttpTestingController);
    return TestBed.inject(AuthService);
  };

  beforeEach(() => localStorage.clear());
  afterEach(() => {
    http.verify();
    localStorage.clear();
  });

  it('login sets the user, exposes the role and stores the session', () => {
    const auth = setup();
    auth.login('admin@example.com', 'pw').subscribe();
    const req = http.expectOne('/api/v1/auth/login');
    expect(req.request.body).toEqual({ email: 'admin@example.com', password: 'pw' });
    req.flush(response());

    expect(auth.isAuthenticated()).toBe(true);
    expect(auth.isAdmin()).toBe(true);
    expect(auth.accessToken()).toBe('access-1');
    expect(JSON.parse(localStorage.getItem('hub.auth')!)).toEqual({ accessToken: 'access-1', refreshToken: 'refresh-1' });
  });

  it('a failed login leaves the user signed out', () => {
    const auth = setup();
    let failed = false;
    auth.login('a@example.com', 'bad').subscribe({ error: () => (failed = true) });
    http.expectOne('/api/v1/auth/login').flush({ title: 'Invalid email or password.' }, { status: 401, statusText: 'Unauthorized' });

    expect(failed).toBe(true);
    expect(auth.isAuthenticated()).toBe(false);
    expect(localStorage.getItem('hub.auth')).toBeNull();
  });

  it('logout clears state and storage and goes to /login', () => {
    const auth = setup();
    const navigate = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);
    auth.login('admin@example.com', 'pw').subscribe();
    http.expectOne('/api/v1/auth/login').flush(response());

    auth.logout();

    expect(auth.isAuthenticated()).toBe(false);
    expect(auth.accessToken()).toBeNull();
    expect(localStorage.getItem('hub.auth')).toBeNull();
    expect(navigate).toHaveBeenCalledWith(['/login']);
  });

  it('restore loads the profile when a session was stored', async () => {
    localStorage.setItem('hub.auth', JSON.stringify({ accessToken: 'a', refreshToken: 'r' }));
    const auth = setup();

    const restored = auth.restore();
    http.expectOne('/api/v1/auth/me').flush(admin);
    await restored;

    expect(auth.user()?.email).toBe('admin@example.com');
  });

  it('restore without a stored session makes no request', async () => {
    const auth = setup();
    await auth.restore();
    http.expectNone('/api/v1/auth/me');
    expect(auth.isAuthenticated()).toBe(false);
  });

  it('restore clears a stale session when the profile cannot be loaded', async () => {
    localStorage.setItem('hub.auth', JSON.stringify({ accessToken: 'a', refreshToken: 'r' }));
    const auth = setup();

    const restored = auth.restore();
    http.expectOne('/api/v1/auth/me').flush(null, { status: 401, statusText: 'Unauthorized' });
    await restored;

    expect(auth.isAuthenticated()).toBe(false);
    expect(localStorage.getItem('hub.auth')).toBeNull();
  });

  it('concurrent refreshes share one request (refresh tokens are single-use)', () => {
    localStorage.setItem('hub.auth', JSON.stringify({ accessToken: 'a', refreshToken: 'r' }));
    const auth = setup();
    const tokens: string[] = [];

    auth.refresh().subscribe((t) => tokens.push(t));
    auth.refresh().subscribe((t) => tokens.push(t));
    http.expectOne('/api/v1/auth/refresh').flush(response('new-access', 'new-refresh'));

    expect(tokens).toEqual(['new-access', 'new-access']);
    expect(auth.accessToken()).toBe('new-access');
  });

  it('refresh without a refresh token fails without a request', () => {
    const auth = setup();
    let failed = false;
    auth.refresh().subscribe({ error: () => (failed = true) });
    http.expectNone('/api/v1/auth/refresh');
    expect(failed).toBe(true);
  });
});

describe('AuthService in dummy mode (default)', () => {
  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    });
  });

  it('restore signs in as the dummy admin without any request', async () => {
    const auth = TestBed.inject(AuthService);
    await auth.restore();
    TestBed.inject(HttpTestingController).verify();
    expect(auth.isAuthenticated()).toBe(true);
    expect(auth.isAdmin()).toBe(true);
  });

  it('login accepts any credentials without calling the API', () => {
    const auth = TestBed.inject(AuthService);
    let email = '';
    auth.login('whoever@example.com', 'anything').subscribe((u) => (email = u.email));
    TestBed.inject(HttpTestingController).expectNone('/api/v1/auth/login');
    expect(email).toBe('dummy@hub.local');
    expect(auth.isAuthenticated()).toBe(true);
  });
});
