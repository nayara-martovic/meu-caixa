using CashBox.Commons.Domains;
using CashBox.Commons.Enums;
using CashBox.Commons.Exceptions;
using CashBox.Commons.Interfaces.Repositories;
using CashBox.Repository.Helpers;
using Microsoft.EntityFrameworkCore;

namespace CashBox.Repository.Repositories
{
    public class RecurringExpenseRepository(CashBoxDbContext context) : IRecurringExpenseRepository
    {
        public Task<List<RecurringExpense>> ListAsync(
            PaymentMethod? paymentMethod, RecurringExpenseType? type, CancellationToken cancellationToken) =>
            context.RecurringExpenses
                .AsNoTracking()
                .Where(x => paymentMethod == null || x.PaymentMethod == paymentMethod)
                .Where(x => type == null || x.Type == type)
                .OrderBy(x => x.Description)
                .ToListAsync(cancellationToken);

        public Task<RecurringExpense?> FindAsync(int id, CancellationToken cancellationToken) =>
            context.RecurringExpenses.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        public Task<RecurringExpense?> FindByNormalizedDescriptionAsync(
            string normalizedDescription, CancellationToken cancellationToken) =>
            context.RecurringExpenses
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.NormalizedDescription == normalizedDescription, cancellationToken);

        public async Task<bool> HasChargesAsync(int id, CancellationToken cancellationToken) =>
            await context.Expenses.AnyAsync(x => x.RecurringExpenseId == id, cancellationToken)
            || await context.CreditCardTransactions.AnyAsync(x => x.RecurringExpenseId == id, cancellationToken);

        public Task<bool> HasChargeAsync(
            int recurringExpenseId, int occurrenceNumber, CancellationToken cancellationToken) =>
            context.CreditCardTransactions
                .Where(x => x.RecurringExpenseId == recurringExpenseId && x.OccurrenceNumber == occurrenceNumber)
                .Select(x => x.Id)
                .Concat(context.Expenses
                    .Where(x => x.RecurringExpenseId == recurringExpenseId && x.OccurrenceNumber == occurrenceNumber)
                    .Select(x => x.Id))
                .AnyAsync(cancellationToken);

        public async Task AddAsync(RecurringExpense entity, CancellationToken cancellationToken)
        {
            context.RecurringExpenses.Add(entity);
            await SaveAsync(cancellationToken);
        }

        public async Task UpdateAsync(RecurringExpense entity, CancellationToken cancellationToken)
        {
            context.RecurringExpenses.Update(entity);
            await SaveAsync(cancellationToken);
        }

        public async Task DeleteAsync(RecurringExpense entity, CancellationToken cancellationToken)
        {
            context.RecurringExpenses.Remove(entity);
            await context.SaveChangesAsync(cancellationToken);
        }

        private async Task SaveAsync(CancellationToken cancellationToken)
        {
            try
            {
                await context.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException exception) when (exception.IsUniqueViolation())
            {
                throw new UniqueKeyException(
                    exception.GetUniqueFields(), "Já existe uma despesa com essa descrição.");
            }
            catch (DbUpdateException exception) when (exception.IsForeignKeyViolation())
            {
                throw new ForeignKeyException("A categoria, o cartão ou o banco informado não existe.");
            }
        }
    }
}
