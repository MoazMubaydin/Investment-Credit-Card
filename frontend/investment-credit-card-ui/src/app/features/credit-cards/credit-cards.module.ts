import { NgModule } from '@angular/core';
import { SharedModule } from '../../shared/shared.module';
import { CreditCardsRoutingModule } from './credit-cards-routing.module';
import { CreditCardDashboardComponent } from './pages/credit-card-dashboard/credit-card-dashboard.component';
import { CreditCardDetailsComponent } from './pages/credit-card-details/credit-card-details.component';
import { IssueCreditCardComponent } from './pages/issue-credit-card/issue-credit-card.component';
import { CardAmountFormComponent } from './components/card-amount-form/card-amount-form.component';

@NgModule({
  declarations: [CreditCardDashboardComponent, CreditCardDetailsComponent, IssueCreditCardComponent, CardAmountFormComponent],
  imports: [SharedModule, CreditCardsRoutingModule]
})
export class CreditCardsModule {}
