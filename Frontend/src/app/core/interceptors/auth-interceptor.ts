// ===== Auth HTTP Interceptor =====
// Functional interceptor that attaches the JWT Bearer token to all outgoing HTTP requests.

import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';

import { AuthService } from '../services/auth';

/**
 * Intercepts outgoing HTTP requests and appends the Authorization header
 * with a Bearer token if the user is authenticated.
 */
export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const token = authService.getToken();

  // If a token exists, clone the request and add the Authorization header
  if (token) {
    const clonedRequest = req.clone({
      setHeaders: {
        Authorization: `Bearer ${token}`,
      },
    });
    return next(clonedRequest);
  }

  // No token — pass the original request through unchanged
  return next(req);
};
