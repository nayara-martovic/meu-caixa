using CashBox.Commons.Domains;
using CashBox.Commons.Enums;
using CashBox.Commons.Helpers;

namespace CashBox.Commons.Contracts
{
    public record ExpenseResponse(
        int Id,
        string Description,
        decimal OriginalAmount,
        decimal Discount,
        decimal FinalAmount,
        DateOnly Date,
        bool IsPaid,
        PaymentMethod PaymentMethod,
        string CategoryId,
        int? BankId,
        int? CreditCardId,
        string? StatementMonth,
        int? RecurringExpenseId,
        int? OccurrenceNumber,
        string? Notes)
    {
        public static ExpenseResponse FromEntity(Expense entity) => new(
            entity.Id,
            entity.Description,
            MoneyHelper.FromCents(entity.OriginalAmountCents),
            MoneyHelper.FromCents(entity.DiscountCents),
            MoneyHelper.FromCents(entity.FinalAmountCents),
            entity.Date,
            entity.IsPaid,
            entity.PaymentMethod,
            entity.CategoryId,
            entity.BankId,
            entity.CreditCardId,
            entity.StatementMonth,
            entity.RecurringExpenseId,
            entity.OccurrenceNumber,
            entity.Notes);
    }
}
