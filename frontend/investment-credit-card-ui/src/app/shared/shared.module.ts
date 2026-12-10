import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { StatusBadgeComponent } from './components/status-badge/status-badge.component';
import { UtilizationBarComponent } from './components/utilization-bar/utilization-bar.component';
import { ErrorAlertComponent } from './components/error-alert/error-alert.component';
import { LoadingIndicatorComponent } from './components/loading-indicator/loading-indicator.component';
import { FieldErrorComponent } from './components/field-error/field-error.component';

const COMPONENTS = [
  StatusBadgeComponent,
  UtilizationBarComponent,
  ErrorAlertComponent,
  LoadingIndicatorComponent,
  FieldErrorComponent
];

@NgModule({
  declarations: COMPONENTS,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  exports: [CommonModule, ReactiveFormsModule, RouterModule, ...COMPONENTS]
})
export class SharedModule {}
