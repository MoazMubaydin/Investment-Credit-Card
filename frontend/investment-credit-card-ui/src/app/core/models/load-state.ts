import { Observable, catchError, map, of, scan, startWith } from 'rxjs';
import { ApiError, isApiError } from './api-error';

export interface LoadState<T> {
  loading: boolean;
  data?: T;
  error?: ApiError;
}

export function toLoadState<T>() {
  return (source: Observable<T>): Observable<LoadState<T>> =>
    source.pipe(
      map(data => ({ loading: false, data })),
      startWith({ loading: true } as LoadState<T>),
      catchError((error: unknown) => of({ loading: false, error: asApiError(error) }))
    );
}

export function asApiError(error: unknown): ApiError {
  return isApiError(error)
    ? error
    : { status: 0, title: 'Error', message: 'An unexpected error occurred.', fieldErrors: {} };
}

export function keepDataWhileReloading<T>() {
  return (source: Observable<LoadState<T>>): Observable<LoadState<T>> =>
    source.pipe(
      scan<LoadState<T>, LoadState<T>>(
        (previous, next) => (next.loading && previous.data !== undefined ? { ...previous, loading: true } : next),
        { loading: true }
      )
    );
}
