namespace CashBox.Commons.Domains
{
    public class CreditCardTransaction
    {
        public int Id { get; set; }

        public int CreditCardId { get; set; }

        public string CategoryId { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateOnly Date { get; set; }

        public long OriginalAmountCents { get; set; }

        public long DiscountCents { get; set; }

        /// <summary>Calculado pelo banco: OriginalAmountCents - DiscountCents.</summary>
        public long FinalAmountCents { get; private set; }

        /// <summary>Mês em que a fatura vence, no formato AAAA-MM.</summary>
        public string StatementMonth { get; set; } = string.Empty;

        public int? RecurringExpenseId { get; set; }

        public int? OccurrenceNumber { get; set; }

        public string? Notes { get; set; }

        public CreditCard CreditCard { get; set; } = null!;

        public Category Category { get; set; } = null!;

        public RecurringExpense? RecurringExpense { get; set; }
    }
}
