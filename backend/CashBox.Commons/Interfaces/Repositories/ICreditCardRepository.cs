using CashBox.Commons.Domains;
using CashBox.Commons.Exceptions;

namespace CashBox.Commons.Interfaces.Repositories
{
    public interface ICreditCardRepository
    {
        Task<List<CreditCard>> ListAsync(CancellationToken cancellationToken);

        Task<CreditCard?> FindAsync(int id, CancellationToken cancellationToken);

        /// <summary>Busca pelo nome, sem diferenciar maiúsculas de minúsculas.</summary>
        Task<CreditCard?> FindByNameAsync(string name, CancellationToken cancellationToken);

        Task<bool> ExistsAsync(int id, CancellationToken cancellationToken);

        /// <summary>Indica se alguma despesa, saída ou gasto do cartão usa o cartão.</summary>
        Task<bool> IsInUseAsync(int id, CancellationToken cancellationToken);

        /// <exception cref="UniqueKeyException">O banco de dados recusou por violação de chave única.</exception>
        Task AddAsync(CreditCard entity, CancellationToken cancellationToken);

        /// <exception cref="UniqueKeyException">O banco de dados recusou por violação de chave única.</exception>
        Task UpdateAsync(CreditCard entity, CancellationToken cancellationToken);

        Task DeleteAsync(CreditCard entity, CancellationToken cancellationToken);
    }
}
