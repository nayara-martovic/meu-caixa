using CashBox.Commons.Domains;
using CashBox.Commons.Helpers;

namespace CashBox.Commons.Contracts
{
    public record CreditCardTransactionResponse(
        int Id,
        int CreditCardId,
        string CategoryId,
        string Description,
        DateOnly Date,
        decimal OriginalAmount,
        decimal Discount,
        decimal FinalAmount,
        string StatementMonth,
        int? RecurringExpenseId,
        int? OccurrenceNumber,
        string? Notes)
    {
        public static CreditCardTransactionResponse FromEntity(CreditCardTransaction entity) => new(
            entity.Id,
            entity.CreditCardId,
            entity.CategoryId,
            entity.Description,
            entity.Date,
            MoneyHelper.FromCents(entity.OriginalAmountCents),
            MoneyHelper.FromCents(entity.DiscountCents),
            MoneyHelper.FromCents(entity.FinalAmountCents),
            entity.StatementMonth,
            entity.RecurringExpenseId,
            entity.OccurrenceNumber,
            entity.Notes);
    }
}
