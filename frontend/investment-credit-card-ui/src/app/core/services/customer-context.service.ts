import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable } from 'rxjs';

const STORAGE_KEY = 'icc.selectedCustomerId';

@Injectable({ providedIn: 'root' })
export class CustomerContextService {
  private readonly selected = new BehaviorSubject<string | null>(localStorage.getItem(STORAGE_KEY));

  readonly selectedCustomerId$: Observable<string | null> = this.selected.asObservable();

  get selectedCustomerId(): string | null {
    return this.selected.value;
  }

  select(customerId: string | null): void {
    if (customerId) {
      localStorage.setItem(STORAGE_KEY, customerId);
    } else {
      localStorage.removeItem(STORAGE_KEY);
    }
    this.selected.next(customerId);
  }
}
