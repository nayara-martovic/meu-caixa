using CashBox.Commons.Enums;

namespace CashBox.Commons.Domains
{
    public class Expense
    {
        public int Id { get; set; }

        public string Description { get; set; } = string.Empty;

        public long OriginalAmountCents { get; set; }

        public long DiscountCents { get; set; }

        /// <summary>Calculado pelo banco: OriginalAmountCents - DiscountCents.</summary>
        public long FinalAmountCents { get; private set; }

        public DateOnly Date { get; set; }

        public bool IsPaid { get; set; }

        public PaymentMethod PaymentMethod { get; set; }

        public string CategoryId { get; set; } = string.Empty;

        public int? BankId { get; set; }

        public int? CreditCardId { get; set; }

        /// <summary>Mês em que a fatura vence, no formato AAAA-MM.</summary>
        public string? StatementMonth { get; set; }

        public int? RecurringExpenseId { get; set; }

        public int? OccurrenceNumber { get; set; }

        public string? Notes { get; set; }

        public Category Category { get; set; } = null!;

        public Bank? Bank { get; set; }

        public CreditCard? CreditCard { get; set; }

        public RecurringExpense? RecurringExpense { get; set; }
    }
}
