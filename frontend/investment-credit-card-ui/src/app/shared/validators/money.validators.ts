import { ValidatorFn, Validators } from '@angular/forms';

export const positiveMoney: ValidatorFn[] = [Validators.required, Validators.min(0.01)];
