import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormBuilder, FormControl, FormGroup } from '@angular/forms';
import { finalize } from 'rxjs';
import { ApiError } from '../../../../core/models/api-error';
import { asApiError } from '../../../../core/models/load-state';
import { RedeemPortfolioResult } from '../../../../core/models/api.models';
import { positiveMoney } from '../../../../shared/validators/money.validators';
import { PortfoliosApiService } from '../../services/portfolios-api.service';

@Component({
  selector: 'app-redeem-form',
  standalone: false,
  templateUrl: './redeem-form.component.html'
})
export class RedeemFormComponent {
  @Input({ required: true }) portfolioId!: string;
  @Input() availableValue = 0;
  @Input() frozen = false;
  @Output() redeemed = new EventEmitter<RedeemPortfolioResult>();

  readonly form: FormGroup<{ amount: FormControl<number | null> }>;
  submitting = false;
  error: ApiError | null = null;
  success: RedeemPortfolioResult | null = null;

  constructor(fb: FormBuilder, private readonly portfoliosApi: PortfoliosApiService) {
    this.form = fb.group({ amount: fb.control<number | null>(null, positiveMoney) });
  }

  submit(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid || this.submitting) {
      return;
    }

    this.submitting = true;
    this.error = null;
    this.success = null;
    this.portfoliosApi
      .redeem(this.portfolioId, Number(this.form.controls.amount.value))
      .pipe(finalize(() => (this.submitting = false)))
      .subscribe({
        next: result => {
          this.success = result;
          this.form.reset();
          this.redeemed.emit(result);
        },
        error: (error: unknown) => (this.error = asApiError(error))
      });
  }
}
