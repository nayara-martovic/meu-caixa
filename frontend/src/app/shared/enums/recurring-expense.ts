// Os valores são os que a API envia e recebe.

export enum RecurringExpenseType {
  Monthly = 'Monthly',
  Yearly = 'Yearly',
  Installment = 'Installment',
}

export enum PaymentMethod {
  Credit = 'Credit',
  Debit = 'Debit',
  BankTransfer = 'BankTransfer',
  AutoDebit = 'AutoDebit',
  Cash = 'Cash',
}
