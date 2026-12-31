using CashBox.Commons.Domains;
using CashBox.Commons.Exceptions;
using CashBox.Commons.Interfaces.Repositories;
using CashBox.Repository.Helpers;
using Microsoft.EntityFrameworkCore;

namespace CashBox.Repository.Repositories
{
    public class ExpenseRepository(CashBoxDbContext context) : IExpenseRepository
    {
        public Task<List<Expense>> ListAsync(CancellationToken cancellationToken) =>
            context.Expenses
                .AsNoTracking()
                .OrderByDescending(x => x.Date)
                .ThenByDescending(x => x.Id)
                .ToListAsync(cancellationToken);

        public Task<Expense?> FindAsync(int id, CancellationToken cancellationToken) =>
            context.Expenses.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        public async Task AddAsync(Expense entity, CancellationToken cancellationToken)
        {
            context.Expenses.Add(entity);
            await SaveAsync(cancellationToken);
        }

        public async Task UpdateAsync(Expense entity, CancellationToken cancellationToken)
        {
            context.Expenses.Update(entity);
            await SaveAsync(cancellationToken);
        }

        public async Task DeleteAsync(Expense entity, CancellationToken cancellationToken)
        {
            context.Expenses.Remove(entity);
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
                    exception.GetUniqueFields(), "Já existe uma saída para essa cobrança da despesa.");
            }
            catch (DbUpdateException exception) when (exception.IsForeignKeyViolation())
            {
                throw new ForeignKeyException("A categoria, o banco, o cartão ou a despesa informada não existe.");
            }
        }
    }
}
