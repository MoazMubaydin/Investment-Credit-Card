import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormBuilder, FormControl, FormGroup } from '@angular/forms';
import { finalize } from 'rxjs';
import { ApiError } from '../../../../core/models/api-error';
import { UseCreditCardResult } from '../../../../core/models/api.models';
import { asApiError } from '../../../../core/models/load-state';
import { positiveMoney } from '../../../../shared/validators/money.validators';
import { CreditCardsApiService } from '../../services/credit-cards-api.service';

@Component({
  selector: 'app-card-amount-form',
  standalone: false,
  templateUrl: './card-amount-form.component.html'
})
export class CardAmountFormComponent {
  @Input({ required: true }) cardId!: string;
  @Input() hint = '';
  @Output() completed = new EventEmitter<UseCreditCardResult>();

  readonly form: FormGroup<{ amount: FormControl<number | null> }>;
  submitting = false;
  error: ApiError | null = null;
  lastResult: UseCreditCardResult | null = null;

  constructor(fb: FormBuilder, private readonly cardsApi: CreditCardsApiService) {
    this.form = fb.group({ amount: fb.control<number | null>(null, positiveMoney) });
  }

  submit(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid || this.submitting) {
      return;
    }

    const amount = Number(this.form.controls.amount.value);

    this.submitting = true;
    this.error = null;
    this.lastResult = null;
    this.cardsApi.use(this.cardId, amount).pipe(finalize(() => (this.submitting = false))).subscribe({
      next: result => {
        this.lastResult = result;
        this.form.reset();
        this.completed.emit(result);
      },
      error: (error: unknown) => (this.error = asApiError(error))
    });
  }
}
