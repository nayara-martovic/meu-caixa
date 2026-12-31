using CashBox.Commons.Domains;
using CashBox.Commons.Exceptions;
using CashBox.Commons.Interfaces.Repositories;
using CashBox.Repository.Helpers;
using Microsoft.EntityFrameworkCore;

namespace CashBox.Repository.Repositories
{
    public class CreditCardTransactionRepository(CashBoxDbContext context) : ICreditCardTransactionRepository
    {
        public Task<List<CreditCardTransaction>> ListAsync(int creditCardId, CancellationToken cancellationToken) =>
            context.CreditCardTransactions
                .AsNoTracking()
                .Where(x => x.CreditCardId == creditCardId)
                .OrderByDescending(x => x.Date)
                .ThenByDescending(x => x.Id)
                .ToListAsync(cancellationToken);

        public Task<CreditCardTransaction?> FindAsync(
            int creditCardId, int id, CancellationToken cancellationToken) =>
            context.CreditCardTransactions.FirstOrDefaultAsync(
                x => x.Id == id && x.CreditCardId == creditCardId, cancellationToken);

        public Task<CreditCardTransaction?> FindByOccurrenceAsync(
            int recurringExpenseId, int occurrenceNumber, CancellationToken cancellationToken) =>
            context.CreditCardTransactions
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.RecurringExpenseId == recurringExpenseId && x.OccurrenceNumber == occurrenceNumber,
                    cancellationToken);

        public async Task AddAsync(CreditCardTransaction entity, CancellationToken cancellationToken)
        {
            context.CreditCardTransactions.Add(entity);
            await SaveAsync(cancellationToken);
        }

        public async Task UpdateAsync(CreditCardTransaction entity, CancellationToken cancellationToken)
        {
            context.CreditCardTransactions.Update(entity);
            await SaveAsync(cancellationToken);
        }

        public async Task DeleteAsync(CreditCardTransaction entity, CancellationToken cancellationToken)
        {
            context.CreditCardTransactions.Remove(entity);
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
                    exception.GetUniqueFields(), "Já existe um gasto para essa cobrança da despesa.");
            }
            catch (DbUpdateException exception) when (exception.IsForeignKeyViolation())
            {
                throw new ForeignKeyException("O cartão, a categoria ou a despesa informada não existe.");
            }
        }
    }
}
