using CashBox.Commons.Domains;
using CashBox.Commons.Exceptions;
using CashBox.Commons.Interfaces.Repositories;
using CashBox.Repository.Helpers;
using Microsoft.EntityFrameworkCore;

namespace CashBox.Repository.Repositories
{
    public class CategoryRepository(CashBoxDbContext context) : ICategoryRepository
    {
        public Task<List<Category>> ListAsync(CancellationToken cancellationToken) =>
            context.Categories
                .AsNoTracking()
                .OrderBy(x => x.Name)
                .ToListAsync(cancellationToken);

        public Task<Category?> FindAsync(string id, CancellationToken cancellationToken) =>
            context.Categories.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        public async Task<Category?> FindByNameAsync(string name, CancellationToken cancellationToken)
        {
            // Compara fora do banco, porque o SQLite não trata "Ú" e "ú" como a mesma letra.
            var entities = await context.Categories.AsNoTracking().ToListAsync(cancellationToken);

            return entities.Find(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
        }

        public Task<bool> ExistsAsync(string id, CancellationToken cancellationToken) =>
            context.Categories.AnyAsync(x => x.Id == id, cancellationToken);

        public async Task<bool> IsInUseAsync(string id, CancellationToken cancellationToken) =>
            await context.RecurringExpenses.AnyAsync(x => x.CategoryId == id, cancellationToken)
            || await context.Expenses.AnyAsync(x => x.CategoryId == id, cancellationToken)
            || await context.CreditCardTransactions.AnyAsync(x => x.CategoryId == id, cancellationToken);

        public async Task AddAsync(Category entity, CancellationToken cancellationToken)
        {
            context.Categories.Add(entity);
            await SaveAsync(cancellationToken);
        }

        public async Task UpdateAsync(Category entity, CancellationToken cancellationToken)
        {
            context.Categories.Update(entity);
            await SaveAsync(cancellationToken);
        }

        public async Task DeleteAsync(Category entity, CancellationToken cancellationToken)
        {
            context.Categories.Remove(entity);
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
                    exception.GetUniqueFields(), "Já existe uma categoria com esse nome.");
            }
        }
    }
}
