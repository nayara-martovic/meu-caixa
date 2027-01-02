import { Component } from '@angular/core';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { RouterLink } from '@angular/router';

interface PageLink {
  title: string;
  description: string;
  icon: string;
  route: string;
}

@Component({
  selector: 'app-home',
  imports: [MatCardModule, MatIconModule, RouterLink],
  templateUrl: './home.html',
})
export class Home {
  /** Páginas exibidas na tela inicial. Uma página nova só precisa de um item aqui. */
  protected readonly pages: PageLink[] = [
    {
      title: 'Transações do cartão',
      description: 'Veja as compras e parcelas de um cartão de crédito.',
      icon: 'credit_card',
      route: '/credit-cards/transactions',
    },
  ];
}
