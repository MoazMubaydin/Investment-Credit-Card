import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { PortfolioDetails, PortfolioSummary, RedeemPortfolioResult } from '../../../core/models/api.models';

@Injectable({ providedIn: 'root' })
export class PortfoliosApiService {
  private readonly baseUrl = `${environment.apiBaseUrl}/portfolios`;

  constructor(private readonly http: HttpClient) {}

  getAll(customerId: string | null): Observable<PortfolioSummary[]> {
    const params = customerId ? new HttpParams().set('customerId', customerId) : undefined;
    return this.http.get<PortfolioSummary[]>(this.baseUrl, { params });
  }

  getById(id: string): Observable<PortfolioDetails> {
    return this.http.get<PortfolioDetails>(`${this.baseUrl}/${id}`);
  }

  redeem(id: string, amount: number): Observable<RedeemPortfolioResult> {
    return this.http.post<RedeemPortfolioResult>(`${this.baseUrl}/${id}/redeem`, { amount });
  }
}
