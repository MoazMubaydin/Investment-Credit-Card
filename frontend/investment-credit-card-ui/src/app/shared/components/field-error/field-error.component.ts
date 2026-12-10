import { Component, Input } from '@angular/core';
import { AbstractControl } from '@angular/forms';

@Component({
  selector: 'app-field-error',
  standalone: false,
  template: `@if (message) { <div class="field-error">{{ message }}</div> }`,
  styles: [`.field-error { color: #a12121; font-size: 12px; margin-top: 4px; }`]
})
export class FieldErrorComponent {
  @Input({ required: true }) control!: AbstractControl | null;
  @Input() label = 'Value';

  get message(): string | null {
    const control = this.control;
    if (!control || !control.errors || !(control.touched || control.dirty)) {
      return null;
    }
    const errors = control.errors;
    if (errors['required']) return `${this.label} is required.`;
    if (errors['min']) return `${this.label} must be greater than zero.`;
    return `${this.label} is invalid.`;
  }
}
