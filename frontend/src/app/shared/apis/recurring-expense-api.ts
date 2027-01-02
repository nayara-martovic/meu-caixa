import { httpResource } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { RecurringExpense } from '@shared/models/recurring-expense';

@Injectable({ providedIn: 'root' })
export class RecurringExpenseApi {
  public list() {
    return httpResource<RecurringExpense[]>(() => '/api/recurring-expenses', { defaultValue: [] });
  }
}
