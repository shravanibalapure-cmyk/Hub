import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { ActivatedRoute, Router, convertToParamMap, provideRouter } from '@angular/router';
import { Login } from './login';
import { DUMMY_AUTH } from '../core/dummy-auth';

describe('Login', () => {
  let http: HttpTestingController;
  let navigateByUrl: ReturnType<typeof vi.spyOn>;

  const setup = (returnUrl: string | null = null) => {
    localStorage.clear();
    TestBed.configureTestingModule({
      imports: [Login],
      providers: [
        provideRouter([]),
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: DUMMY_AUTH, useValue: false },
        { provide: ActivatedRoute, useValue: { snapshot: { queryParamMap: convertToParamMap(returnUrl ? { returnUrl } : {}) } } },
      ],
    });
    http = TestBed.inject(HttpTestingController);
    navigateByUrl = vi.spyOn(TestBed.inject(Router), 'navigateByUrl').mockResolvedValue(true);
    const fixture = TestBed.createComponent(Login);
    fixture.detectChanges();
    return fixture;
  };

  const fill = (fixture: ReturnType<typeof setup>, email: string, password: string) => {
    const el = fixture.nativeElement as HTMLElement;
    const set = (id: string, value: string) => {
      const input = el.querySelector<HTMLInputElement>(`#${id}`)!;
      input.value = value;
      input.dispatchEvent(new Event('input'));
    };
    set('login-email', email);
    set('login-password', password);
    el.querySelector('form')!.dispatchEvent(new Event('submit'));
    fixture.detectChanges();
  };

  const loginResponse = { accessToken: 'a', refreshToken: 'r', accessTokenExpiresAtUtc: '', user: { id: '1', email: 'a@example.com', displayName: 'A', globalRole: 'Member', isActive: true, createdAtUtc: '' } };

  afterEach(() => {
    http.verify();
    localStorage.clear();
  });

  it('does not call the API when the form is invalid and shows field errors', () => {
    const fixture = setup();
    fill(fixture, 'not-an-email', '');

    http.expectNone('/api/v1/auth/login');
    const el = fixture.nativeElement as HTMLElement;
    expect(el.querySelector('[data-testid="email-error"]')).toBeTruthy();
    expect(el.querySelector('[data-testid="password-error"]')).toBeTruthy();
  });

  it('signs in and navigates home', () => {
    const fixture = setup();
    fill(fixture, 'a@example.com', 'secret-password');

    http.expectOne('/api/v1/auth/login').flush(loginResponse);

    expect(navigateByUrl).toHaveBeenCalledWith('/');
  });

  it('returns to the originally requested page', () => {
    const fixture = setup('/admin/users');
    fill(fixture, 'a@example.com', 'secret-password');
    http.expectOne('/api/v1/auth/login').flush(loginResponse);

    expect(navigateByUrl).toHaveBeenCalledWith('/admin/users');
  });

  it.each(['https://evil.example/phish', '//evil.example'])('ignores an external returnUrl (%s)', (url) => {
    const fixture = setup(url);
    fill(fixture, 'a@example.com', 'secret-password');
    http.expectOne('/api/v1/auth/login').flush(loginResponse);

    expect(navigateByUrl).toHaveBeenCalledWith('/');
  });

  it('shows a generic message on 401 and stays on the page', () => {
    const fixture = setup();
    fill(fixture, 'a@example.com', 'wrong-password');

    http.expectOne('/api/v1/auth/login').flush({ title: 'Invalid email or password.' }, { status: 401, statusText: 'Unauthorized' });
    fixture.detectChanges();

    expect((fixture.nativeElement as HTMLElement).querySelector('[data-testid="login-error"]')?.textContent).toContain('Invalid email or password.');
    expect(navigateByUrl).not.toHaveBeenCalled();
  });
});
