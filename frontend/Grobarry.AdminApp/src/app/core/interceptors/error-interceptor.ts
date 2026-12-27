import { HttpInterceptorFn } from '@angular/common/http';
import { catchError, throwError } from 'rxjs';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  return next(req).pipe(
    catchError(error => {
      const message = error.error?.error ?? error.error?.title ?? error.message ?? 'Unexpected request error';
      console.error(message);
      return throwError(() => new Error(message));
    }),
  );
};
