import { HttpClient, httpResource } from '@angular/common/http';
import { inject, Injectable, Signal } from '@angular/core';
import {
  CreditCard,
  CreditCardTransaction,
  CreditCardTransactionRequest,
} from '@shared/models/credit-card';

@Injectable({ providedIn: 'root' })
export class CreditCardApi {
  private readonly http = inject(HttpClient);

  public list() {
    return httpResource<CreditCard[]>(() => '/api/credit-cards', { defaultValue: [] });
  }

  /** Lista as transações do cartão e busca de novo quando o cartão muda. */
  public listTransactions(creditCardId: Signal<number | undefined>) {
    return httpResource<CreditCardTransaction[]>(
      () => {
        const id = creditCardId();

        return id === undefined ? undefined : `/api/credit-cards/${id}/transactions`;
      },
      { defaultValue: [] },
    );
  }

  public createTransaction(creditCardId: number, request: CreditCardTransactionRequest) {
    return this.http.post<CreditCardTransaction>(
      `/api/credit-cards/${creditCardId}/transactions`,
      request,
    );
  }

  public updateTransaction(
    creditCardId: number,
    id: number,
    request: CreditCardTransactionRequest,
  ) {
    return this.http.put<CreditCardTransaction>(
      `/api/credit-cards/${creditCardId}/transactions/${id}`,
      request,
    );
  }
}
