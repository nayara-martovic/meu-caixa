import { httpResource } from '@angular/common/http';
import { Injectable, Signal } from '@angular/core';
import { CreditCard, CreditCardTransaction } from '@shared/models/credit-card';

@Injectable({ providedIn: 'root' })
export class CreditCardApi {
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
}
