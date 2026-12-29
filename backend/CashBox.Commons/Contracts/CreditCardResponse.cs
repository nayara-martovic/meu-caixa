using CashBox.Commons.Domains;

namespace CashBox.Commons.Contracts
{
    public record CreditCardResponse(
        int Id,
        string Name,
        long CreditLimitCents,
        long? MonthlySpendingGoalCents,
        int ClosingDay,
        int DueDay,
        bool IsActive)
    {
        public static CreditCardResponse FromEntity(CreditCard entity) => new(
            entity.Id,
            entity.Name,
            entity.CreditLimitCents,
            entity.MonthlySpendingGoalCents,
            entity.ClosingDay,
            entity.DueDay,
            entity.IsActive);
    }
}
