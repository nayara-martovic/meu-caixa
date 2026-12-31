using CashBox.Commons.Domains;
using CashBox.Commons.Helpers;

namespace CashBox.Commons.Contracts
{
    public record CreditCardResponse(
        int Id,
        string Name,
        decimal CreditLimit,
        decimal? MonthlySpendingGoal,
        int ClosingDay,
        int DueDay,
        bool IsActive)
    {
        public static CreditCardResponse FromEntity(CreditCard entity) => new(
            entity.Id,
            entity.Name,
            MoneyHelper.FromCents(entity.CreditLimitCents),
            MoneyHelper.FromCents(entity.MonthlySpendingGoalCents),
            entity.ClosingDay,
            entity.DueDay,
            entity.IsActive);
    }
}
