import { signal } from '@angular/core';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { AuthService } from '../../core/auth.service';
import { User } from '../../core/auth.models';
import { UsersPage } from './users-page';

const user = (id: string, name: string, role: User['globalRole'] = 'Member', isActive = true): User => ({
  id,
  email: `${name.toLowerCase()}@example.com`,
  displayName: name,
  globalRole: role,
  isActive,
  createdAtUtc: '2026-01-01T00:00:00Z',
});

const page = (items: User[], totalCount = items.length) => ({ items, page: 1, pageSize: 10, totalCount });

describe('UsersPage', () => {
  let http: HttpTestingController;

  const setup = () => {
    TestBed.configureTestingModule({
      imports: [UsersPage],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: AuthService, useValue: { user: signal(user('1', 'Admin', 'Admin')) } },
      ],
    });
    http = TestBed.inject(HttpTestingController);
    const fixture = TestBed.createComponent(UsersPage);
    http.expectOne((r) => r.url === '/api/v1/users' && r.params.get('page') === '1').flush(
      page([user('1', 'Admin', 'Admin'), user('2', 'Bea'), user('3', 'Cy', 'Viewer', false)]),
    );
    fixture.detectChanges();
    return fixture;
  };

  afterEach(() => http.verify());

  const rows = (f: ReturnType<typeof setup>) =>
    Array.from((f.nativeElement as HTMLElement).querySelectorAll<HTMLElement>('[data-testid="user-row"]'));

  it('lists users with role and status', () => {
    const fixture = setup();
    const text = rows(fixture).map((r) => r.textContent!.replace(/\s+/g, ' '));

    expect(text).toHaveLength(3);
    expect(text[1]).toContain('Bea');
    expect(text[1]).toContain('Active');
    expect(text[2]).toContain('Deactivated');
    expect(text[2]).toContain('Reactivate');
  });

  it("disables role and deactivate controls on the admin's own row", () => {
    const fixture = setup();
    const own = rows(fixture)[0];
    const others = rows(fixture)[1];

    expect(own.querySelector('select')!.disabled).toBe(true);
    expect(own.querySelector('button')!.disabled).toBe(true);
    expect(others.querySelector('select')!.disabled).toBe(false);
    expect(others.querySelector('button')!.disabled).toBe(false);
  });

  it('deactivates a user with PATCH and updates the row', () => {
    const fixture = setup();
    rows(fixture)[1].querySelector('button')!.click();

    const req = http.expectOne('/api/v1/users/2');
    expect(req.request.method).toBe('PATCH');
    expect(req.request.body).toEqual({ isActive: false });
    req.flush(user('2', 'Bea', 'Member', false));
    fixture.detectChanges();

    expect(rows(fixture)[1].textContent).toContain('Deactivated');
  });

  it('changes a role with PATCH', () => {
    const fixture = setup();
    const select = rows(fixture)[1].querySelector('select')!;
    select.value = 'Viewer';
    select.dispatchEvent(new Event('change'));

    const req = http.expectOne('/api/v1/users/2');
    expect(req.request.body).toEqual({ globalRole: 'Viewer' });
    req.flush(user('2', 'Bea', 'Viewer'));
  });

  it('shows the server message and reloads when an update is rejected', () => {
    const fixture = setup();
    rows(fixture)[1].querySelector('button')!.click();

    http.expectOne('/api/v1/users/2').flush({ title: 'Nope.' }, { status: 409, statusText: 'Conflict' });
    http.expectOne((r) => r.url === '/api/v1/users').flush(page([user('1', 'Admin', 'Admin'), user('2', 'Bea')]));
    fixture.detectChanges();

    expect((fixture.nativeElement as HTMLElement).querySelector('[data-testid="users-error"]')?.textContent).toContain('Nope.');
  });

  it('creates a user, then reloads the list', () => {
    const fixture = setup();
    const el = fixture.nativeElement as HTMLElement;
    el.querySelector<HTMLButtonElement>('button')!.click(); // "New user"
    fixture.detectChanges();

    const set = (id: string, value: string) => {
      const input = el.querySelector<HTMLInputElement>(`#${id}`)!;
      input.value = value;
      input.dispatchEvent(new Event('input'));
    };
    set('new-email', 'dee@example.com');
    set('new-name', 'Dee');
    set('new-password', 'long-enough-password');
    el.querySelector('form')!.dispatchEvent(new Event('submit'));

    const create = http.expectOne('/api/v1/users');
    expect(create.request.method).toBe('POST');
    expect(create.request.body).toEqual({
      email: 'dee@example.com',
      displayName: 'Dee',
      password: 'long-enough-password',
      globalRole: 'Member',
    });
    create.flush(user('4', 'Dee'));
    http.expectOne((r) => r.url === '/api/v1/users' && r.method === 'GET').flush(page([user('4', 'Dee')]));
  });

  it('shows the API error when creation fails (e.g. duplicate email)', () => {
    const fixture = setup();
    const el = fixture.nativeElement as HTMLElement;
    el.querySelector<HTMLButtonElement>('button')!.click();
    fixture.detectChanges();
    const set = (id: string, value: string) => {
      const input = el.querySelector<HTMLInputElement>(`#${id}`)!;
      input.value = value;
      input.dispatchEvent(new Event('input'));
    };
    set('new-email', 'bea@example.com');
    set('new-name', 'Bea 2');
    set('new-password', 'long-enough-password');
    el.querySelector('form')!.dispatchEvent(new Event('submit'));

    http.expectOne('/api/v1/users').flush({ title: 'A user with this email already exists.' }, { status: 409, statusText: 'Conflict' });
    fixture.detectChanges();

    expect(el.querySelector('[data-testid="create-error"]')?.textContent).toContain('already exists');
  });

  it('does not submit an invalid create form', () => {
    const fixture = setup();
    const el = fixture.nativeElement as HTMLElement;
    el.querySelector<HTMLButtonElement>('button')!.click();
    fixture.detectChanges();
    el.querySelector('form')!.dispatchEvent(new Event('submit'));

    http.expectNone((r) => r.method === 'POST');
  });
});
