import { Component, Input } from '@angular/core';
import { ApiError } from '../../../core/models/api-error';

@Component({
  selector: 'app-error-alert',
  standalone: false,
  template: `
    @if (error) {
      <div class="alert" role="alert">
        <strong>{{ error.title }}</strong>
        <div>{{ error.message }}</div>
        @if (fieldMessages.length) {
          <ul>
            @for (message of fieldMessages; track message) {
              <li>{{ message }}</li>
            }
          </ul>
        }
      </div>
    }
  `,
  styles: [`
    .alert { background: #fdecec; border: 1px solid #f2b8b8; color: #7f1d1d; padding: 10px 14px; border-radius: 6px; margin: 8px 0; }
    ul { margin: 6px 0 0; padding-left: 18px; }
  `]
})
export class ErrorAlertComponent {
  @Input() error?: ApiError | null;

  get fieldMessages(): string[] {
    return this.error ? Object.values(this.error.fieldErrors).flat() : [];
  }
}
