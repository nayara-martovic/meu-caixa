using CashBox.Commons.Domains;
using CashBox.Commons.Exceptions;
using CashBox.Commons.Interfaces.Repositories;
using CashBox.Repository.Helpers;
using Microsoft.EntityFrameworkCore;

namespace CashBox.Repository.Repositories
{
    public class BankRepository(CashBoxDbContext context) : IBankRepository
    {
        public Task<List<Bank>> ListAsync(CancellationToken cancellationToken) =>
            context.Banks
                .AsNoTracking()
                .OrderBy(x => x.Name)
                .ToListAsync(cancellationToken);

        public Task<Bank?> FindAsync(int id, CancellationToken cancellationToken) =>
            context.Banks.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        public async Task<Bank?> FindByNameAsync(string name, CancellationToken cancellationToken)
        {
            // Compara fora do banco, porque o SQLite não trata "Ú" e "ú" como a mesma letra.
            var entities = await context.Banks.AsNoTracking().ToListAsync(cancellationToken);

            return entities.Find(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
        }

        public Task<bool> ExistsAsync(int id, CancellationToken cancellationToken) =>
            context.Banks.AnyAsync(x => x.Id == id, cancellationToken);

        public async Task<bool> IsInUseAsync(int id, CancellationToken cancellationToken) =>
            await context.RecurringExpenses.AnyAsync(x => x.BankId == id, cancellationToken)
            || await context.Expenses.AnyAsync(x => x.BankId == id, cancellationToken)
            || await context.Incomes.AnyAsync(x => x.BankId == id, cancellationToken);

        public async Task AddAsync(Bank entity, CancellationToken cancellationToken)
        {
            context.Banks.Add(entity);
            await SaveAsync(cancellationToken);
        }

        public async Task UpdateAsync(Bank entity, CancellationToken cancellationToken)
        {
            context.Banks.Update(entity);
            await SaveAsync(cancellationToken);
        }

        public async Task DeleteAsync(Bank entity, CancellationToken cancellationToken)
        {
            context.Banks.Remove(entity);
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
                    exception.GetUniqueFields(), "Já existe um banco com esse nome.");
            }
        }
    }
}
