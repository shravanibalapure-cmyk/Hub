import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { App } from './app';
import { User } from './core/auth.models';
import { AuthService } from './core/auth.service';

describe('App', () => {
  const current = signal<User | null>(null);
  const authStub = { user: current, isAdmin: signal(false), logout: vi.fn() };

  beforeEach(async () => {
    current.set(null);
    authStub.isAdmin.set(false);
    authStub.logout.mockClear();
    await TestBed.configureTestingModule({
      imports: [App],
      providers: [provideRouter([]), { provide: AuthService, useValue: authStub }],
    }).compileComponents();
  });

  const render = async () => {
    const fixture = TestBed.createComponent(App);
    await fixture.whenStable();
    return fixture.nativeElement as HTMLElement;
  };

  it('renders the shell with a router outlet', async () => {
    const el = await render();
    expect(el.querySelector('header')?.textContent).toContain('Hub');
    expect(el.querySelector('router-outlet')).toBeTruthy();
  });

  it('hides user controls when signed out', async () => {
    const el = await render();
    expect(el.querySelector('[data-testid="current-user"]')).toBeNull();
    expect(el.textContent).not.toContain('Sign out');
    expect(el.textContent).not.toContain('Users');
  });

  it('shows the user, sign-out, and the Users link only for admins', async () => {
    current.set({ id: '1', email: 'a@example.com', displayName: 'Ada', globalRole: 'Member', isActive: true, createdAtUtc: '' });
    let el = await render();
    expect(el.querySelector('[data-testid="current-user"]')?.textContent).toContain('Ada');
    expect(el.textContent).not.toContain('Users');

    authStub.isAdmin.set(true);
    el = await render();
    expect(el.textContent).toContain('Users');

    Array.from(el.querySelectorAll('button')).find((b) => b.textContent?.includes('Sign out'))!.click();
    expect(authStub.logout).toHaveBeenCalled();
  });
});
