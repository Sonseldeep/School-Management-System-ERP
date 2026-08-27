import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, switchMap, throwError } from 'rxjs';
import { AuthService } from '../auth/auth.service';

// Endpoints that must never get a Bearer token attached, and must never
// trigger the refresh-on-401 flow themselves (that would recurse into
// "401 -> refresh -> 401 -> refresh -> ..." for a dead/missing cookie).
const PUBLIC_AUTH_PATHS = [
  '/auth/register',
  '/auth/login',
  '/auth/refresh',
  '/auth/verify-email',
  '/auth/resend-verification',
  '/auth/forgot-password',
  '/auth/reset-password',
];

function isPublicAuthPath(url: string): boolean {
  return PUBLIC_AUTH_PATHS.some((path) => url.includes(path));
}

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  const isPublic = isPublicAuthPath(req.url);
  const token = authService.getAccessToken();

  const authorizedReq = !isPublic && token
    ? req.clone({ setHeaders: { Authorization: `Bearer ${token}` } })
    : req;

  return next(authorizedReq).pipe(
    catchError((error: unknown) => {
      const isUnauthorized = error instanceof HttpErrorResponse && error.status === 401;

      if (!isUnauthorized || isPublic) {
        return throwError(() => error);
      }

      // refreshOnce() is single-flight (see AuthService) -- if a refresh is
      // already running for a different concurrent request, this just waits
      // on that same result instead of starting a second HTTP call.
      return authService.refreshOnce().pipe(
        switchMap((response) => {
          const retryReq = req.clone({ setHeaders: { Authorization: `Bearer ${response.accessToken}` } });
          return next(retryReq);
        }),
        catchError((refreshError) => {
          authService.clearSession();
          router.navigate(['/login']);
          return throwError(() => refreshError);
        }),
      );
    }),
  );
};
