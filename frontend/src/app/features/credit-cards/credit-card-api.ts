import { httpResource } from '@angular/common/http';
import { Injectable, Signal } from '@angular/core';

export interface CreditCard {
  id: number;
  name: string;
  creditLimit: number;
  monthlySpendingGoal: number | null;
  closingDay: number;
  dueDay: number;
  isActive: boolean;
}

export interface CreditCardTransaction {
  id: number;
  creditCardId: number;
  categoryId: string;
  description: string;
  /** Data no formato `yyyy-MM-dd`. */
  date: string;
  originalAmount: number;
  discount: number;
  finalAmount: number;
  /** Mês da fatura no formato `yyyy-MM`. */
  statementMonth: string;
  recurringExpenseId: number | null;
  occurrenceNumber: number | null;
  notes: string | null;
}

@Injectable({ providedIn: 'root' })
export class CreditCardApi {
  list() {
    return httpResource<CreditCard[]>(() => '/api/credit-cards', { defaultValue: [] });
  }

  /** Lista as transações do cartão e busca de novo quando o cartão muda. */
  listTransactions(creditCardId: Signal<number | undefined>) {
    return httpResource<CreditCardTransaction[]>(
      () => {
        const id = creditCardId();

        return id === undefined ? undefined : `/api/credit-cards/${id}/transactions`;
      },
      { defaultValue: [] },
    );
  }
}
