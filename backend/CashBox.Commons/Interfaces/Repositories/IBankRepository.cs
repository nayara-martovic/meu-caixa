using CashBox.Commons.Domains;
using CashBox.Commons.Exceptions;

namespace CashBox.Commons.Interfaces.Repositories
{
    public interface IBankRepository
    {
        Task<List<Bank>> ListAsync(CancellationToken cancellationToken);

        Task<Bank?> FindAsync(int id, CancellationToken cancellationToken);

        /// <summary>Busca pelo nome, sem diferenciar maiúsculas de minúsculas.</summary>
        Task<Bank?> FindByNameAsync(string name, CancellationToken cancellationToken);

        Task<bool> ExistsAsync(int id, CancellationToken cancellationToken);

        /// <summary>Indica se alguma despesa, saída ou entrada usa o banco.</summary>
        Task<bool> IsInUseAsync(int id, CancellationToken cancellationToken);

        /// <exception cref="UniqueKeyException">O banco de dados recusou por violação de chave única.</exception>
        Task AddAsync(Bank entity, CancellationToken cancellationToken);

        /// <exception cref="UniqueKeyException">O banco de dados recusou por violação de chave única.</exception>
        Task UpdateAsync(Bank entity, CancellationToken cancellationToken);

        Task DeleteAsync(Bank entity, CancellationToken cancellationToken);
    }
}
