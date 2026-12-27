namespace CashBox.Commons.Domains
{
    public class Income
    {
        public int Id { get; set; }

        public string Description { get; set; } = string.Empty;

        public long OriginalAmountCents { get; set; }

        public long DiscountCents { get; set; }

        /// <summary>Calculado pelo banco: OriginalAmountCents - DiscountCents.</summary>
        public long FinalAmountCents { get; private set; }

        public DateOnly Date { get; set; }

        public bool IsReceived { get; set; }

        public int? BankId { get; set; }

        public string? Notes { get; set; }
        
        public Bank? Bank { get; set; }
    }
}
