import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, switchMap, throwError } from 'rxjs';
import { AuthService } from './auth.service';
import { DUMMY_AUTH } from './dummy-auth';

const isAuthEndpoint = (url: string) => /\/api\/v1\/auth\/(login|refresh)$/.test(url);

/**
 * Central 401 handling: refresh the access token once and retry the request; if that fails the session is
 * over, so sign out and go to the login page. Other errors pass through for the caller to display.
 */
export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthService); // must be resolved synchronously, inside the injection context
  if (inject(DUMMY_AUTH)) return next(req); // dummy mode: there is no real session to expire
  return next(req).pipe(
    catchError((err: unknown) => {
      const unauthorized = err instanceof HttpErrorResponse && err.status === 401;
      if (!unauthorized || !req.url.startsWith('/api/') || isAuthEndpoint(req.url)) return throwError(() => err);

      return auth.refresh().pipe(
        switchMap((token) => next(req.clone({ setHeaders: { Authorization: `Bearer ${token}` } }))),
        catchError((retryErr: unknown) => {
          // Refresh failed, or the retried call is still unauthorized: the session is over.
          if (retryErr instanceof HttpErrorResponse && retryErr.status !== 401) return throwError(() => retryErr);
          auth.logout();
          return throwError(() => err);
        }),
      );
    }),
  );
};
