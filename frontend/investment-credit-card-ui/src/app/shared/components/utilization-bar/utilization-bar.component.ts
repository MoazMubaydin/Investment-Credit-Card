import { Component, Input } from '@angular/core';

const WARNING_THRESHOLD = 75;
const CRITICAL_THRESHOLD = 100;

@Component({
  selector: 'app-utilization-bar',
  standalone: false,
  template: `
    <div class="bar" role="progressbar" [attr.aria-valuenow]="percentage" aria-valuemin="0" aria-valuemax="100">
      <div class="bar__fill" [ngClass]="level" [style.width.%]="clamped"></div>
    </div>
    <span class="bar__label">{{ percentage | number: '1.0-2' }}%</span>
  `,
  styleUrl: './utilization-bar.component.scss'
})
export class UtilizationBarComponent {
  @Input({ required: true }) percentage = 0;

  get clamped(): number {
    return Math.min(Math.max(this.percentage, 0), 100);
  }

  get level(): string {
    if (this.percentage >= CRITICAL_THRESHOLD) {
      return 'bar__fill--critical';
    }
    return this.percentage >= WARNING_THRESHOLD ? 'bar__fill--warning' : 'bar__fill--ok';
  }
}
