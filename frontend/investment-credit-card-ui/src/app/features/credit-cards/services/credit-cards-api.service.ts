import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';
import {
  CardTransaction,
  CloseCreditCardResult,
  CreditCardDetails,
  CreditCardSummary,
  IssueCreditCardRequest,
  IssueCreditCardResult,
  UseCreditCardResult
} from '../../../core/models/api.models';

@Injectable({ providedIn: 'root' })
export class CreditCardsApiService {
  private readonly baseUrl = `${environment.apiBaseUrl}/credit-cards`;

  constructor(private readonly http: HttpClient) {}

  getAll(customerId: string | null): Observable<CreditCardSummary[]> {
    const params = customerId ? new HttpParams().set('customerId', customerId) : undefined;
    return this.http.get<CreditCardSummary[]>(this.baseUrl, { params });
  }

  getById(id: string): Observable<CreditCardDetails> {
    return this.http.get<CreditCardDetails>(`${this.baseUrl}/${id}`);
  }

  getUsageHistory(id: string): Observable<CardTransaction[]> {
    return this.http.get<CardTransaction[]>(`${this.baseUrl}/${id}/usage-history`);
  }

  issue(request: IssueCreditCardRequest): Observable<IssueCreditCardResult> {
    return this.http.post<IssueCreditCardResult>(`${this.baseUrl}/issue`, request);
  }

  use(id: string, amount: number): Observable<UseCreditCardResult> {
    return this.http.post<UseCreditCardResult>(`${this.baseUrl}/${id}/use`, { amount });
  }

  close(id: string): Observable<CloseCreditCardResult> {
    return this.http.post<CloseCreditCardResult>(`${this.baseUrl}/${id}/close`, {});
  }
}
