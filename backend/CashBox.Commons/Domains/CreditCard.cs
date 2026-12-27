namespace CashBox.Commons.Domains
{
    public class CreditCard
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public long CreditLimitCents { get; set; }

        public long? MonthlySpendingGoalCents { get; set; }

        public int ClosingDay { get; set; }

        public int DueDay { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
