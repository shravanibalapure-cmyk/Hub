import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { ActivatedRouteSnapshot, Router, RouterStateSnapshot, UrlTree, provideRouter } from '@angular/router';
import { adminGuard, authGuard, guestGuard } from './auth.guards';
import { AuthService } from './auth.service';

describe('route guards', () => {
  const authState = { isAuthenticated: signal(false), isAdmin: signal(false) };

  beforeEach(() => {
    authState.isAuthenticated.set(false);
    authState.isAdmin.set(false);
    TestBed.configureTestingModule({
      providers: [provideRouter([]), { provide: AuthService, useValue: authState }],
    });
  });

  const run = (guard: typeof authGuard, url = '/incidents') =>
    TestBed.runInInjectionContext(() =>
      guard({} as ActivatedRouteSnapshot, { url } as RouterStateSnapshot),
    );

  const serialize = (result: unknown) => TestBed.inject(Router).serializeUrl(result as UrlTree);

  it('authGuard lets signed-in users through', () => {
    authState.isAuthenticated.set(true);
    expect(run(authGuard)).toBe(true);
  });

  it('authGuard redirects anonymous users to /login and remembers the target', () => {
    expect(serialize(run(authGuard, '/admin/users'))).toBe('/login?returnUrl=%2Fadmin%2Fusers');
  });

  it('adminGuard allows admins', () => {
    authState.isAdmin.set(true);
    expect(run(adminGuard)).toBe(true);
  });

  it('adminGuard sends non-admins home', () => {
    authState.isAuthenticated.set(true);
    expect(serialize(run(adminGuard))).toBe('/');
  });

  it('guestGuard allows anonymous users and bounces signed-in users away from /login', () => {
    expect(run(guestGuard)).toBe(true);
    authState.isAuthenticated.set(true);
    expect(serialize(run(guestGuard))).toBe('/');
  });
});
