import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { authInterceptor } from './auth.interceptor';
import { AuthResponse } from './auth.models';
import { AuthService } from './auth.service';
import { errorInterceptor } from './error.interceptor';
import { DUMMY_AUTH } from './dummy-auth';

const user = { id: '1', email: 'a@example.com', displayName: 'A', globalRole: 'Member', isActive: true, createdAtUtc: '' } as const;
const tokens = (accessToken: string): AuthResponse => ({
  accessToken,
  refreshToken: `${accessToken}-refresh`,
  accessTokenExpiresAtUtc: '',
  user,
});

describe('HTTP interceptors', () => {
  let client: HttpClient;
  let http: HttpTestingController;
  let auth: AuthService;
  let navigate: ReturnType<typeof vi.spyOn>;

  beforeEach(() => {
    localStorage.clear();
    localStorage.setItem('hub.auth', JSON.stringify({ accessToken: 'old', refreshToken: 'old-refresh' }));
    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        provideHttpClient(withInterceptors([authInterceptor, errorInterceptor])),
        provideHttpClientTesting(),
        { provide: DUMMY_AUTH, useValue: false },
      ],
    });
    client = TestBed.inject(HttpClient);
    http = TestBed.inject(HttpTestingController);
    auth = TestBed.inject(AuthService);
    navigate = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);
  });

  afterEach(() => {
    http.verify();
    localStorage.clear();
  });

  it('attaches the bearer token to API calls only', () => {
    client.get('/api/v1/users').subscribe();
    expect(http.expectOne('/api/v1/users').request.headers.get('Authorization')).toBe('Bearer old');

    client.get('/health').subscribe();
    expect(http.expectOne('/health').request.headers.has('Authorization')).toBe(false);
  });

  it('does not attach the token to login or refresh', () => {
    client.post('/api/v1/auth/login', {}).subscribe();
    expect(http.expectOne('/api/v1/auth/login').request.headers.has('Authorization')).toBe(false);
  });

  it('on 401 refreshes once and retries the request with the new token', () => {
    let result: unknown;
    client.get('/api/v1/users').subscribe((r) => (result = r));

    http.expectOne('/api/v1/users').flush(null, { status: 401, statusText: 'Unauthorized' });
    const refresh = http.expectOne('/api/v1/auth/refresh');
    expect(refresh.request.body).toEqual({ refreshToken: 'old-refresh' });
    refresh.flush(tokens('new'));
    const retry = http.expectOne('/api/v1/users');
    expect(retry.request.headers.get('Authorization')).toBe('Bearer new');
    retry.flush({ ok: true });

    expect(result).toEqual({ ok: true });
    expect(navigate).not.toHaveBeenCalled();
  });

  it('signs out and goes to /login when the refresh fails', () => {
    let failed = false;
    client.get('/api/v1/users').subscribe({ error: () => (failed = true) });

    http.expectOne('/api/v1/users').flush(null, { status: 401, statusText: 'Unauthorized' });
    http.expectOne('/api/v1/auth/refresh').flush(null, { status: 401, statusText: 'Unauthorized' });

    expect(failed).toBe(true);
    expect(auth.accessToken()).toBeNull();
    expect(navigate).toHaveBeenCalledWith(['/login']);
  });

  it('does not loop: a 401 on the retried request signs out', () => {
    client.get('/api/v1/users').subscribe({ error: () => undefined });

    http.expectOne('/api/v1/users').flush(null, { status: 401, statusText: 'Unauthorized' });
    http.expectOne('/api/v1/auth/refresh').flush(tokens('new'));
    http.expectOne('/api/v1/users').flush(null, { status: 401, statusText: 'Unauthorized' });

    expect(navigate).toHaveBeenCalledWith(['/login']);
  });

  it('passes 403 through untouched (no refresh, no sign-out)', () => {
    let status = 0;
    client.get('/api/v1/users').subscribe({ error: (e) => (status = e.status) });

    http.expectOne('/api/v1/users').flush(null, { status: 403, statusText: 'Forbidden' });

    expect(status).toBe(403);
    expect(navigate).not.toHaveBeenCalled();
  });

  it('a failed login is not treated as an expired session', () => {
    let status = 0;
    client.post('/api/v1/auth/login', {}).subscribe({ error: (e) => (status = e.status) });

    http.expectOne('/api/v1/auth/login').flush(null, { status: 401, statusText: 'Unauthorized' });

    expect(status).toBe(401);
    expect(navigate).not.toHaveBeenCalled();
  });
});
