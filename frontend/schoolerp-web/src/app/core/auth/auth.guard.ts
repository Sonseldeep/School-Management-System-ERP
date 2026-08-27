import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { catchError, map, of } from 'rxjs';
import { AuthService } from './auth.service';

// This is a UX convenience, NOT the security boundary -- it just stops an
// unauthenticated user from loading a page whose API calls will fail anyway.
// The API's [Authorize] attributes are the real authorization check (design
// doc Section 15: "never treat hiding a UI element as authorization").
export const authGuard: CanActivateFn = () => {
  const authService = inject(AuthService);
  const router = inject(Router);

  if (authService.isAuthenticated()) {
    return true;
  }

  // No in-memory token yet -- could just be a hard page reload, which wipes
  // it by design. Try a silent refresh via the cookie before redirecting.
  return authService.tryRestoreSession().pipe(
    map((restored) => (restored ? true : router.createUrlTree(['/login']))),
    catchError(() => of(router.createUrlTree(['/login']))),
  );
};
