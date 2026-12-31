using CashBox.Commons.Domains;
using CashBox.Commons.Exceptions;

namespace CashBox.Commons.Interfaces.Repositories
{
    public interface ICategoryRepository
    {
        Task<List<Category>> ListAsync(CancellationToken cancellationToken);

        Task<Category?> FindAsync(string id, CancellationToken cancellationToken);

        /// <summary>Busca pelo nome, sem diferenciar maiúsculas de minúsculas.</summary>
        Task<Category?> FindByNameAsync(string name, CancellationToken cancellationToken);

        Task<bool> ExistsAsync(string id, CancellationToken cancellationToken);

        /// <summary>Indica se alguma despesa, saída ou gasto do cartão usa a categoria.</summary>
        Task<bool> IsInUseAsync(string id, CancellationToken cancellationToken);

        /// <exception cref="UniqueKeyException">O banco recusou por violação de chave única.</exception>
        Task AddAsync(Category entity, CancellationToken cancellationToken);

        /// <exception cref="UniqueKeyException">O banco recusou por violação de chave única.</exception>
        Task UpdateAsync(Category entity, CancellationToken cancellationToken);

        Task DeleteAsync(Category entity, CancellationToken cancellationToken);
    }
}
