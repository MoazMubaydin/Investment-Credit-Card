import { Component } from '@angular/core';
import { Observable, switchMap } from 'rxjs';
import { CustomerContextService } from '../../../../core/services/customer-context.service';
import { LoadState, toLoadState } from '../../../../core/models/load-state';
import { PortfolioSummary } from '../../../../core/models/api.models';
import { PortfoliosApiService } from '../../services/portfolios-api.service';

@Component({
  selector: 'app-portfolio-dashboard',
  standalone: false,
  templateUrl: './portfolio-dashboard.component.html'
})
export class PortfolioDashboardComponent {
  readonly state$: Observable<LoadState<PortfolioSummary[]>>;

  constructor(customerContext: CustomerContextService, portfoliosApi: PortfoliosApiService) {
    this.state$ = customerContext.selectedCustomerId$.pipe(
      switchMap(customerId => portfoliosApi.getAll(customerId).pipe(toLoadState()))
    );
  }
}
