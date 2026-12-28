using CashBox.Commons.Domains;

namespace CashBox.Commons.Interfaces.Repositories
{
    public interface ICategoryRepository
    {
        Task<List<Category>> ListAsync(CancellationToken cancellationToken);

        Task<Category?> FindAsync(string id, CancellationToken cancellationToken);

        Task<bool> ExistsAsync(string id, CancellationToken cancellationToken);

        /// <summary>Indica se alguma despesa, saída ou gasto do cartão usa a categoria.</summary>
        Task<bool> IsInUseAsync(string id, CancellationToken cancellationToken);

        Task AddAsync(Category entity, CancellationToken cancellationToken);

        Task UpdateAsync(Category entity, CancellationToken cancellationToken);

        Task DeleteAsync(Category entity, CancellationToken cancellationToken);
    }
}
