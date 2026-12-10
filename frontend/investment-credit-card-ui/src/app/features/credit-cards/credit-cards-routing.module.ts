import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { CreditCardDashboardComponent } from './pages/credit-card-dashboard/credit-card-dashboard.component';
import { CreditCardDetailsComponent } from './pages/credit-card-details/credit-card-details.component';
import { IssueCreditCardComponent } from './pages/issue-credit-card/issue-credit-card.component';

const routes: Routes = [
  { path: '', component: CreditCardDashboardComponent, title: 'Credit cards' },
  { path: 'issue', component: IssueCreditCardComponent, title: 'Issue credit card' },
  { path: ':id', component: CreditCardDetailsComponent, title: 'Credit card details' }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class CreditCardsRoutingModule {}
