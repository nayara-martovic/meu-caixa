export type RecurringExpenseType = 'Monthly' | 'Yearly' | 'Installment';

export type PaymentMethod = 'Credit' | 'Debit' | 'BankTransfer' | 'AutoDebit' | 'Cash';

export interface RecurringExpense {
  id: number;
  description: string;
  type: RecurringExpenseType;
  isVariableAmount: boolean;
  /** Data no formato `yyyy-MM-dd`. */
  startDate: string;
  /** Data no formato `yyyy-MM-dd`. */
  endDate: string | null;
  billingDay: number;
  paymentMethod: PaymentMethod;
  installmentCount: number | null;
  installmentAmount: number | null;
  amount: number;
  categoryId: string;
  creditCardId: number | null;
  bankId: number | null;
  isActive: boolean;
}
