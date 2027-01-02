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

/** Dados para cadastrar ou alterar uma transação. O cartão vai na URL. */
export type CreditCardTransactionRequest = Omit<
  CreditCardTransaction,
  'id' | 'creditCardId' | 'finalAmount'
>;
