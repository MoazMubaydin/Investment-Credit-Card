import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'portfolios' },
  { path: 'portfolios', loadChildren: () => import('./features/portfolios/portfolios.module').then(m => m.PortfoliosModule) },
  { path: 'credit-cards', loadChildren: () => import('./features/credit-cards/credit-cards.module').then(m => m.CreditCardsModule) },
  { path: '**', redirectTo: 'portfolios' }
];

@NgModule({
  imports: [RouterModule.forRoot(routes, { bindToComponentInputs: false })],
  exports: [RouterModule]
})
export class AppRoutingModule {}
