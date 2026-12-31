import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    pathMatch: 'full',
    title: 'MeuCaixa',
    loadComponent: () => import('./features/home/home').then((m) => m.Home),
  },
  {
    path: 'credit-cards/transactions',
    title: 'Transações do cartão | MeuCaixa',
    loadComponent: () =>
      import('./features/credit-cards/credit-card-transactions/credit-card-transactions').then(
        (m) => m.CreditCardTransactions,
      ),
  },
  { path: '**', redirectTo: '' },
];
