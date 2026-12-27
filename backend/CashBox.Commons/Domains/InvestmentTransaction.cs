using CashBox.Commons.Enums;

namespace CashBox.Commons.Domains
{
    public class InvestmentTransaction
    {
        public int Id { get; set; }

        public int InvestmentId { get; set; }

        public InvestmentTransactionType Type { get; set; }

        public long AmountCents { get; set; }

        public DateOnly Date { get; set; }

        public Investment Investment { get; set; } = null!;
    }
}
