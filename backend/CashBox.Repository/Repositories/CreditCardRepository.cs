using CashBox.Commons.Domains;
using CashBox.Commons.Exceptions;
using CashBox.Commons.Interfaces.Repositories;
using CashBox.Repository.Helpers;
using Microsoft.EntityFrameworkCore;

namespace CashBox.Repository.Repositories
{
    public class CreditCardRepository(CashBoxDbContext context) : ICreditCardRepository
    {
        public Task<List<CreditCard>> ListAsync(CancellationToken cancellationToken) =>
            context.CreditCards
                .AsNoTracking()
                .OrderBy(x => x.Name)
                .ToListAsync(cancellationToken);

        public Task<CreditCard?> FindAsync(int id, CancellationToken cancellationToken) =>
            context.CreditCards.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        public async Task<CreditCard?> FindByNameAsync(string name, CancellationToken cancellationToken)
        {
            // Compara fora do banco, porque o SQLite não trata "Ú" e "ú" como a mesma letra.
            var entities = await context.CreditCards.AsNoTracking().ToListAsync(cancellationToken);

            return entities.Find(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
        }

        public Task<bool> ExistsAsync(int id, CancellationToken cancellationToken) =>
            context.CreditCards.AnyAsync(x => x.Id == id, cancellationToken);

        public async Task<bool> IsInUseAsync(int id, CancellationToken cancellationToken) =>
            await context.CreditCardTransactions.AnyAsync(x => x.CreditCardId == id, cancellationToken)
            || await context.RecurringExpenses.AnyAsync(x => x.CreditCardId == id, cancellationToken)
            || await context.Expenses.AnyAsync(x => x.CreditCardId == id, cancellationToken);

        public async Task AddAsync(CreditCard entity, CancellationToken cancellationToken)
        {
            context.CreditCards.Add(entity);
            await SaveAsync(cancellationToken);
        }

        public async Task UpdateAsync(CreditCard entity, CancellationToken cancellationToken)
        {
            context.CreditCards.Update(entity);
            await SaveAsync(cancellationToken);
        }

        public async Task DeleteAsync(CreditCard entity, CancellationToken cancellationToken)
        {
            context.CreditCards.Remove(entity);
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
                    exception.GetUniqueFields(), "Já existe um cartão com esse nome.");
            }
        }
    }
}
