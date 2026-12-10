import { Component, DestroyRef, OnInit, inject } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, FormControl, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { finalize, switchMap } from 'rxjs';
import { ApiError } from '../../../../core/models/api-error';
import { PortfolioSummary } from '../../../../core/models/api.models';
import { asApiError } from '../../../../core/models/load-state';
import { CustomerContextService } from '../../../../core/services/customer-context.service';
import { positiveMoney } from '../../../../shared/validators/money.validators';
import { PortfoliosApiService } from '../../../portfolios/services/portfolios-api.service';
import { CreditCardsApiService } from '../../services/credit-cards-api.service';

interface IssueCardForm {
  portfolioId: FormControl<string | null>;
  lienAmount: FormControl<number | null>;
}

@Component({
  selector: 'app-issue-credit-card',
  standalone: false,
  templateUrl: './issue-credit-card.component.html'
})
export class IssueCreditCardComponent implements OnInit {
  private readonly destroyRef = inject(DestroyRef);

  readonly form: FormGroup<IssueCardForm>;
  portfolios: PortfolioSummary[] = [];
  loadingPortfolios = true;
  loadError: ApiError | null = null;
  submitting = false;
  submitError: ApiError | null = null;

  constructor(
    fb: FormBuilder,
    private readonly route: ActivatedRoute,
    private readonly router: Router,
    private readonly customerContext: CustomerContextService,
    private readonly portfoliosApi: PortfoliosApiService,
    private readonly cardsApi: CreditCardsApiService
  ) {
    this.form = fb.group<IssueCardForm>({
      portfolioId: fb.control<string | null>(null, Validators.required),
      lienAmount: fb.control<number | null>(null, positiveMoney)
    });
  }

  get selectedPortfolio(): PortfolioSummary | undefined {
    return this.portfolios.find(p => p.id === this.form?.controls.portfolioId.value);
  }

  ngOnInit(): void {
    this.customerContext.selectedCustomerId$
      .pipe(
        switchMap(customerId => {
          this.loadingPortfolios = true;
          this.loadError = null;
          return this.portfoliosApi.getAll(customerId);
        }),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe({
        next: portfolios => {
          this.portfolios = portfolios;
          this.loadingPortfolios = false;
          this.preselectPortfolio();
        },
        error: (error: unknown) => {
          this.loadError = asApiError(error);
          this.loadingPortfolios = false;
        }
      });
  }

  submit(): void {
    this.form.markAllAsTouched();
    const portfolio = this.selectedPortfolio;
    if (this.form.invalid || !portfolio || this.submitting) {
      return;
    }

    this.submitting = true;
    this.submitError = null;
    this.cardsApi
      .issue({
        portfolioId: portfolio.id,
        lienAmount: Number(this.form.controls.lienAmount.value)
      })
      .pipe(finalize(() => (this.submitting = false)))
      .subscribe({
        next: result => this.router.navigate(['/credit-cards', result.creditCardId]),
        error: (error: unknown) => (this.submitError = asApiError(error))
      });
  }

  private preselectPortfolio(): void {
    const requested = this.route.snapshot.queryParamMap.get('portfolioId');
    const current = this.form.controls.portfolioId.value;
    const candidate = [requested, current].find(id => this.portfolios.some(p => p.id === id && !p.isFrozen));
    this.form.controls.portfolioId.setValue(candidate ?? null);
  }
}
