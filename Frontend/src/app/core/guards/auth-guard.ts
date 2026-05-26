// ===== Auth Route Guard =====
// Functional guard that protects routes from unauthenticated access.

import { CanActivateFn, Router } from '@angular/router';
import { inject } from '@angular/core';

import { AuthService } from '../services/auth';

/**
 * Functional CanActivate guard.
 * Allows navigation if the user is authenticated.
 * Redirects to /login if the user is not authenticated.
 */
export const authGuard: CanActivateFn = (route, state) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  if (authService.isAuthenticated()) {
    return true;
  }

  // User is not authenticated — redirect to login page
  router.navigate(['/login'], {
    queryParams: { returnUrl: state.url },
  });
  return false;
};
