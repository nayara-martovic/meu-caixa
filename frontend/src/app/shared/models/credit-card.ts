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
