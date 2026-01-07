import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Auth } from './auth';

/**
 * Attaches JWT Authorization header to outgoing HTTP requests
 * when a valid token is available.
 */
export const tokenInterceptor: HttpInterceptorFn = (request, next) => {
  const authService = inject(Auth);
  const token = authService.token;

  if (!token) {
    return next(request);
  }

  const authorizedRequest = request.clone({
    setHeaders: {
      Authorization: `Bearer ${token}`,
    },
  });

  return next(authorizedRequest);
};
