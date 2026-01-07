import { inject } from '@angular/core';
import { Router, type CanActivateFn, type UrlTree } from '@angular/router';
import { Auth } from './auth';

/**
 * Authentication guard to protect secured routes.
 * Redirects unauthenticated users to the login page.
 */
export const authGuard: CanActivateFn = (): boolean | UrlTree => {
  const authService = inject(Auth);
  const router = inject(Router);

  // Early return for authenticated users
  if (authService.isAuthenticated()) {
    return true;
  }

  // Prefer UrlTree over navigate() for guards
  return router.createUrlTree(['/login']);
};

