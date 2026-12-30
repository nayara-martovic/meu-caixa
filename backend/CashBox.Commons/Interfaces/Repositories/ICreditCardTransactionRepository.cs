using CashBox.Commons.Domains;
using CashBox.Commons.Exceptions;

namespace CashBox.Commons.Interfaces.Repositories
{
    public interface ICreditCardTransactionRepository
    {
        /// <summary>Lista os gastos do cartão, do mais recente para o mais antigo.</summary>
        Task<List<CreditCardTransaction>> ListAsync(int creditCardId, CancellationToken cancellationToken);

        /// <summary>Busca um gasto do cartão. Se o gasto for de outro cartão, não encontra.</summary>
        Task<CreditCardTransaction?> FindAsync(int creditCardId, int id, CancellationToken cancellationToken);

        /// <summary>Busca o gasto de uma cobrança da despesa.</summary>
        Task<CreditCardTransaction?> FindByOccurrenceAsync(
            int recurringExpenseId, int occurrenceNumber, CancellationToken cancellationToken);

        /// <exception cref="UniqueKeyException">O banco de dados recusou por violação de chave única.</exception>
        /// <exception cref="ForeignKeyException">O banco de dados recusou por violação de chave estrangeira.</exception>
        Task AddAsync(CreditCardTransaction entity, CancellationToken cancellationToken);

        /// <exception cref="UniqueKeyException">O banco de dados recusou por violação de chave única.</exception>
        /// <exception cref="ForeignKeyException">O banco de dados recusou por violação de chave estrangeira.</exception>
        Task UpdateAsync(CreditCardTransaction entity, CancellationToken cancellationToken);

        Task DeleteAsync(CreditCardTransaction entity, CancellationToken cancellationToken);
    }
}
