import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-loading-indicator',
  standalone: false,
  template: `<div class="loading"><span class="spinner" aria-hidden="true"></span>{{ text }}</div>`,
  styles: [`
    .loading { display: flex; align-items: center; gap: 10px; color: #4a5361; padding: 16px 0; }
    .spinner { width: 16px; height: 16px; border: 2px solid #cbd2db; border-top-color: #1d4f91; border-radius: 50%; animation: spin 0.8s linear infinite; }
    @keyframes spin { to { transform: rotate(360deg); } }
  `]
})
export class LoadingIndicatorComponent {
  @Input() text = 'Loading…';
}
