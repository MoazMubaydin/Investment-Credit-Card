import { Component } from '@angular/core';
import { BehaviorSubject, Observable, combineLatest, finalize, switchMap } from 'rxjs';
import { ApiError } from '../../../../core/models/api-error';
import { CreditCardSummary, DelinquencyRunResult } from '../../../../core/models/api.models';
import { LoadState, asApiError, keepDataWhileReloading, toLoadState } from '../../../../core/models/load-state';
import { CustomerContextService } from '../../../../core/services/customer-context.service';
import { CreditCardsApiService } from '../../services/credit-cards-api.service';
import { DelinquencyJobsApiService } from '../../services/delinquency-jobs-api.service';

@Component({
  selector: 'app-credit-card-dashboard',
  standalone: false,
  templateUrl: './credit-card-dashboard.component.html'
})
export class CreditCardDashboardComponent {
  private readonly reload$ = new BehaviorSubject<void>(undefined);
  readonly state$: Observable<LoadState<CreditCardSummary[]>>;

  jobRunning = false;
  jobResult: DelinquencyRunResult | null = null;
  jobError: ApiError | null = null;

  constructor(
    customerContext: CustomerContextService,
    cardsApi: CreditCardsApiService,
    private readonly jobsApi: DelinquencyJobsApiService
  ) {
    this.state$ = combineLatest([customerContext.selectedCustomerId$, this.reload$]).pipe(
      switchMap(([customerId]) => cardsApi.getAll(customerId).pipe(toLoadState())),
      keepDataWhileReloading()
    );
  }

  runDelinquencyCheck(): void {
    this.jobRunning = true;
    this.jobError = null;
    this.jobResult = null;
    this.jobsApi
      .runDelinquencyCheck()
      .pipe(finalize(() => (this.jobRunning = false)))
      .subscribe({
        next: result => {
          this.jobResult = result;
          this.reload$.next();
        },
        error: (error: unknown) => (this.jobError = asApiError(error))
      });
  }
}
