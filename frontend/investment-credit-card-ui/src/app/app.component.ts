import { Component, DestroyRef, OnInit, inject } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl } from '@angular/forms';
import { Customer } from './core/models/api.models';
import { ApiError } from './core/models/api-error';
import { asApiError } from './core/models/load-state';
import { CustomerContextService } from './core/services/customer-context.service';
import { CustomersApiService } from './core/services/customers-api.service';

@Component({
  selector: 'app-root',
  standalone: false,
  templateUrl: './app.component.html',
  styleUrl: './app.component.scss'
})
export class AppComponent implements OnInit {
  private readonly destroyRef = inject(DestroyRef);

  readonly customerControl = new FormControl<string | null>(null);
  customers: Customer[] = [];
  customersError: ApiError | null = null;

  constructor(
    private readonly customersApi: CustomersApiService,
    private readonly customerContext: CustomerContextService
  ) {}

  ngOnInit(): void {
    this.customerControl.setValue(this.customerContext.selectedCustomerId, { emitEvent: false });
    this.customerControl.valueChanges
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(customerId => this.customerContext.select(customerId));

    this.customersApi.getAll().subscribe({
      next: customers => {
        this.customers = customers;
        const selected = this.customerControl.value;
        if (selected && !customers.some(c => c.id === selected)) {
          this.customerControl.setValue(null);
        }
      },
      error: (error: unknown) => (this.customersError = asApiError(error))
    });
  }
}
