import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, computed, effect, inject, input, viewChild } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatSelectModule } from '@angular/material/select';
import { MatSort, MatSortModule } from '@angular/material/sort';
import { MatTableDataSource, MatTableModule } from '@angular/material/table';
import { Router } from '@angular/router';
import { getApiErrorMessage } from '@core/api-error';
import { CategoryApi } from '@shared/apis/category-api';
import { CreditCardApi } from '@shared/apis/credit-card-api';
import { parseId } from '@shared/helpers/parse-id';
import { CreditCardTransaction } from '@shared/models/credit-card';

interface TransactionRow extends CreditCardTransaction {
  categoryName: string;
}

@Component({
  selector: 'app-credit-card-transactions',
  imports: [
    CurrencyPipe,
    DatePipe,
    MatButtonModule,
    MatFormFieldModule,
    MatProgressBarModule,
    MatSelectModule,
    MatSortModule,
    MatTableModule,
  ],
  templateUrl: './credit-card-transactions.html',
})
export class CreditCardTransactions {
  private readonly router = inject(Router);
  private readonly creditCardApi = inject(CreditCardApi);

  /** Id do cartão, vindo da URL: `?creditCardId=1`. */
  public readonly creditCardId = input<string>();

  /** Mês da fatura, vindo da URL: `?statementMonth=2027-01`. */
  public readonly statementMonth = input<string>();

  private readonly sort = viewChild(MatSort);

  protected readonly creditCards = this.creditCardApi.list();
  protected readonly categories = inject(CategoryApi).list();

  /** Cartão da URL ou, sem ele, o primeiro cartão ativo. */
  protected readonly selectedCardId = computed(() => {
    const id = parseId(this.creditCardId());

    if (id !== undefined) {
      return id;
    }

    const cards = this.creditCards.hasValue() ? this.creditCards.value() : [];

    return (cards.find((card) => card.isActive) ?? cards.at(0))?.id;
  });

  protected readonly transactions = this.creditCardApi.listTransactions(this.selectedCardId);

  protected readonly isLoading = computed(
    () =>
      this.creditCards.isLoading() || this.categories.isLoading() || this.transactions.isLoading(),
  );

  protected readonly errorMessage = computed(() => {
    const error = this.creditCards.error() ?? this.transactions.error() ?? this.categories.error();

    return error ? getApiErrorMessage(error) : null;
  });

  private readonly rows = computed<TransactionRow[]>(() => {
    if (!this.transactions.hasValue()) {
      return [];
    }

    const categories = this.categories.hasValue() ? this.categories.value() : [];
    const names = new Map(categories.map((category) => [category.id, category.name]));

    return this.transactions.value().map((transaction) => ({
      ...transaction,
      categoryName: names.get(transaction.categoryId) ?? transaction.categoryId,
    }));
  });

  /** Meses com transações no cartão, do mais recente para o mais antigo. */
  protected readonly statementMonths = computed(() =>
    [...new Set(this.rows().map((row) => row.statementMonth))].sort().reverse(),
  );

  /** Mês da URL ou, se o cartão não tem transações nele, `null`, que mostra todas as faturas. */
  protected readonly selectedMonth = computed(() => {
    const month = this.statementMonth();

    return month && this.statementMonths().includes(month) ? month : null;
  });

  private readonly filteredRows = computed(() => {
    const month = this.selectedMonth();

    return month ? this.rows().filter((row) => row.statementMonth === month) : this.rows();
  });

  protected readonly dataSource = new MatTableDataSource<TransactionRow>();

  protected readonly columns = [
    'date',
    'description',
    'categoryName',
    'statementMonth',
    'originalAmount',
    'discount',
    'finalAmount',
  ];

  constructor() {
    effect(() => {
      this.dataSource.data = this.filteredRows();
    });

    effect(() => {
      this.dataSource.sort = this.sort() ?? null;
    });
  }

  /** Troca o cartão e volta a mostrar todas as faturas. */
  protected selectCard(creditCardId: number): void {
    this.router.navigate([], { queryParams: { creditCardId } });
  }

  protected selectMonth(statementMonth: string | null): void {
    this.router.navigate([], { queryParams: { statementMonth }, queryParamsHandling: 'merge' });
  }

  protected reload(): void {
    this.creditCards.reload();
    this.categories.reload();
    this.transactions.reload();
  }
}
