import { Component } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { BehaviorSubject, Observable, combineLatest, map, switchMap } from 'rxjs';
import { LoadState, keepDataWhileReloading, toLoadState } from '../../../../core/models/load-state';
import { PortfolioDetails } from '../../../../core/models/api.models';
import { PortfoliosApiService } from '../../services/portfolios-api.service';

@Component({
  selector: 'app-portfolio-details',
  standalone: false,
  templateUrl: './portfolio-details.component.html'
})
export class PortfolioDetailsComponent {
  private readonly reload$ = new BehaviorSubject<void>(undefined);
  readonly state$: Observable<LoadState<PortfolioDetails>>;

  constructor(route: ActivatedRoute, portfoliosApi: PortfoliosApiService) {
    const id$ = route.paramMap.pipe(map(params => params.get('id') ?? ''));
    this.state$ = combineLatest([id$, this.reload$]).pipe(
      switchMap(([id]) => portfoliosApi.getById(id).pipe(toLoadState())),
      keepDataWhileReloading()
    );
  }

  refresh(): void {
    this.reload$.next();
  }
}
