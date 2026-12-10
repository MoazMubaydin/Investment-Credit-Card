import { NgModule } from '@angular/core';
import { SharedModule } from '../../shared/shared.module';
import { PortfoliosRoutingModule } from './portfolios-routing.module';
import { PortfolioDashboardComponent } from './pages/portfolio-dashboard/portfolio-dashboard.component';
import { PortfolioDetailsComponent } from './pages/portfolio-details/portfolio-details.component';
import { RedeemFormComponent } from './components/redeem-form/redeem-form.component';

@NgModule({
  declarations: [PortfolioDashboardComponent, PortfolioDetailsComponent, RedeemFormComponent],
  imports: [SharedModule, PortfoliosRoutingModule]
})
export class PortfoliosModule {}
