import { Injectable } from '@angular/core';
import { HttpErrorResponse, HttpEvent, HttpHandler, HttpInterceptor, HttpRequest } from '@angular/common/http';
import { Observable, catchError, throwError } from 'rxjs';
import { ApiError } from '../models/api-error';

interface ProblemDetails {
  title?: string;
  detail?: string;
  code?: string;
  errors?: Record<string, string[]>;
}

@Injectable()
export class ApiErrorInterceptor implements HttpInterceptor {
  intercept(request: HttpRequest<unknown>, next: HttpHandler): Observable<HttpEvent<unknown>> {
    return next.handle(request).pipe(catchError((error: HttpErrorResponse) => throwError(() => this.toApiError(error))));
  }

  private toApiError(error: HttpErrorResponse): ApiError {
    if (error.status === 0) {
      return {
        status: 0,
        title: 'Network error',
        message: 'The server could not be reached. Is the backend running?',
        fieldErrors: {}
      };
    }

    const problem = (typeof error.error === 'object' && error.error !== null ? error.error : {}) as ProblemDetails;
    return {
      status: error.status,
      title: problem.title ?? error.statusText ?? 'Error',
      message: problem.detail ?? problem.title ?? 'The request failed.',
      code: problem.code,
      fieldErrors: problem.errors ?? {}
    };
  }
}
