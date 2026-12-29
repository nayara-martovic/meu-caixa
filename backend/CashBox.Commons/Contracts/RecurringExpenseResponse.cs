using CashBox.Commons.Domains;
using CashBox.Commons.Enums;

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
        long? InstallmentAmountCents,
        long AmountCents,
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
            entity.InstallmentAmountCents,
            entity.AmountCents,
            entity.CategoryId,
            entity.CreditCardId,
            entity.BankId,
            entity.IsActive);
    }
}
