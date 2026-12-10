import { Component } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { BehaviorSubject, Observable, combineLatest, finalize, forkJoin, map, switchMap } from 'rxjs';
import { ApiError } from '../../../../core/models/api-error';
import { CardTransaction, CloseCreditCardResult, CreditCardDetails } from '../../../../core/models/api.models';
import { LoadState, asApiError, keepDataWhileReloading, toLoadState } from '../../../../core/models/load-state';
import { CreditCardsApiService } from '../../services/credit-cards-api.service';

interface CardDetailsView {
  card: CreditCardDetails;
  history: CardTransaction[];
}

@Component({
  selector: 'app-credit-card-details',
  standalone: false,
  templateUrl: './credit-card-details.component.html'
})
export class CreditCardDetailsComponent {
  private readonly reload$ = new BehaviorSubject<void>(undefined);
  readonly state$: Observable<LoadState<CardDetailsView>>;

  confirmingClose = false;
  closing = false;
  closeError: ApiError | null = null;
  closeResult: CloseCreditCardResult | null = null;

  constructor(route: ActivatedRoute, private readonly cardsApi: CreditCardsApiService) {
    const id$ = route.paramMap.pipe(map(params => params.get('id') ?? ''));
    this.state$ = combineLatest([id$, this.reload$]).pipe(
      switchMap(([id]) =>
        forkJoin({ card: cardsApi.getById(id), history: cardsApi.getUsageHistory(id) }).pipe(toLoadState())
      ),
      keepDataWhileReloading()
    );
  }

  refresh(): void {
    this.reload$.next();
  }

  requestClose(): void {
    this.closeError = null;
    this.confirmingClose = true;
  }

  cancelClose(): void {
    this.confirmingClose = false;
  }

  confirmClose(cardId: string): void {
    this.closing = true;
    this.cardsApi
      .close(cardId)
      .pipe(finalize(() => {
        this.closing = false;
        this.confirmingClose = false;
      }))
      .subscribe({
        next: result => {
          this.closeResult = result;
          this.refresh();
        },
        error: (error: unknown) => (this.closeError = asApiError(error))
      });
  }
}
