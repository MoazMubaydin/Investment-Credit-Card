import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { DelinquencyRunResult } from '../../../core/models/api.models';

@Injectable({ providedIn: 'root' })
export class DelinquencyJobsApiService {
  private readonly baseUrl = `${environment.apiBaseUrl}/jobs`;

  constructor(private readonly http: HttpClient) {}

  runDelinquencyCheck(): Observable<DelinquencyRunResult> {
    return this.http.post<DelinquencyRunResult>(`${this.baseUrl}/run-delinquency-check`, {});
  }
}
