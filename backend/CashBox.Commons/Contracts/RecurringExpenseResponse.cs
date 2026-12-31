using CashBox.Commons.Domains;
using CashBox.Commons.Enums;
using CashBox.Commons.Helpers;

namespace CashBox.Commons.Contracts
{
    public record RecurringExpenseResponse(
        int Id,
        string Description,
        RecurringExpenseType Type,
        bool IsVariableAmount,
        DateOnly StartDate,
        DateOnly? EndDate,
        int BillingDay,
        PaymentMethod PaymentMethod,
        int? InstallmentCount,
        decimal? InstallmentAmount,
        decimal Amount,
        string CategoryId,
        int? CreditCardId,
        int? BankId,
        bool IsActive)
    {
        public static RecurringExpenseResponse FromEntity(RecurringExpense entity) => new(
            entity.Id,
            entity.Description,
            entity.Type,
            entity.IsVariableAmount,
            entity.StartDate,
            entity.EndDate,
            entity.BillingDay,
            entity.PaymentMethod,
            entity.InstallmentCount,
            MoneyHelper.FromCents(entity.InstallmentAmountCents),
            MoneyHelper.FromCents(entity.AmountCents),
            entity.CategoryId,
            entity.CreditCardId,
            entity.BankId,
            entity.IsActive);
    }
}
