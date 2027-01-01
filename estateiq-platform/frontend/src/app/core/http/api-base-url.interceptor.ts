import { inject } from '@angular/core';
import type { HttpInterceptorFn } from '@angular/common/http';
import { API_BASE_URL } from '../config/api-base-url';

export const apiBaseUrlInterceptor: HttpInterceptorFn = (request, next) => {
  if (!request.url.startsWith('/')) {
    return next(request);
  }

  const baseUrl = inject(API_BASE_URL).replace(/\/$/, '');
  const url = request.url.startsWith(`${baseUrl}/`) ? request.url : `${baseUrl}${request.url}`;

  return next(request.clone({ url }));
};
