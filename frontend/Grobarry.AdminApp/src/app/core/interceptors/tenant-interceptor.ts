import { HttpInterceptorFn } from '@angular/common/http';

export const tenantInterceptor: HttpInterceptorFn = (req, next) => {
  const tenantId = localStorage.getItem('tenantId');
  if (!tenantId || !req.url.includes('/api/')) return next(req);
  return next(req.clone({ setHeaders: { 'X-Tenant-Id': tenantId } }));
};
