using CashBox.Commons.Domains;
using CashBox.Commons.Exceptions;

namespace CashBox.Commons.Interfaces.Repositories
{
    public interface IExpenseRepository
    {
        /// <summary>Lista as saídas, da mais recente para a mais antiga.</summary>
        Task<List<Expense>> ListAsync(CancellationToken cancellationToken);

        Task<Expense?> FindAsync(int id, CancellationToken cancellationToken);

        /// <exception cref="UniqueKeyException">O banco de dados recusou por violação de chave única.</exception>
        /// <exception cref="ForeignKeyException">O banco de dados recusou por violação de chave estrangeira.</exception>
        Task AddAsync(Expense entity, CancellationToken cancellationToken);

        /// <exception cref="UniqueKeyException">O banco de dados recusou por violação de chave única.</exception>
        /// <exception cref="ForeignKeyException">O banco de dados recusou por violação de chave estrangeira.</exception>
        Task UpdateAsync(Expense entity, CancellationToken cancellationToken);

        Task DeleteAsync(Expense entity, CancellationToken cancellationToken);
    }
}
