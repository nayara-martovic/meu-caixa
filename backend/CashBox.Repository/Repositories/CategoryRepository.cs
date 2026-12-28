using CashBox.Commons.Domains;
using CashBox.Commons.Interfaces.Repositories;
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

        public Task<bool> ExistsAsync(string id, CancellationToken cancellationToken) =>
            context.Categories.AnyAsync(x => x.Id == id, cancellationToken);

        public async Task<bool> IsInUseAsync(string id, CancellationToken cancellationToken) =>
            await context.RecurringExpenses.AnyAsync(x => x.CategoryId == id, cancellationToken)
            || await context.Expenses.AnyAsync(x => x.CategoryId == id, cancellationToken)
            || await context.CreditCardTransactions.AnyAsync(x => x.CategoryId == id, cancellationToken);

        public async Task AddAsync(Category entity, CancellationToken cancellationToken)
        {
            context.Categories.Add(entity);
            await context.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateAsync(Category entity, CancellationToken cancellationToken)
        {
            context.Categories.Update(entity);
            await context.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(Category entity, CancellationToken cancellationToken)
        {
            context.Categories.Remove(entity);
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
