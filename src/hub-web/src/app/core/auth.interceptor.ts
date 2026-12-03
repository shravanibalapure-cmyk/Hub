import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { AuthService } from './auth.service';

const isAuthEndpoint = (url: string) => /\/api\/v1\/auth\/(login|refresh)$/.test(url);

/** Attaches the bearer token to API calls (never to anything else, e.g. /health or third parties). */
export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const token = inject(AuthService).accessToken();
  if (!token || !req.url.startsWith('/api/') || isAuthEndpoint(req.url)) return next(req);
  return next(req.clone({ setHeaders: { Authorization: `Bearer ${token}` } }));
};
