using CashBox.Commons.Domains;
using CashBox.Commons.Enums;
using CashBox.Commons.Exceptions;

namespace CashBox.Commons.Interfaces.Repositories
{
    public interface IRecurringExpenseRepository
    {
        /// <summary>Lista em ordem de descrição. Cada filtro é opcional: sem nenhum, traz todas as despesas.</summary>
        Task<List<RecurringExpense>> ListAsync(
            PaymentMethod? paymentMethod, RecurringExpenseType? type, CancellationToken cancellationToken);

        Task<RecurringExpense?> FindAsync(int id, CancellationToken cancellationToken);

        /// <summary>Busca pela descrição já normalizada: em minúsculas e sem acentos.</summary>
        Task<RecurringExpense?> FindByNormalizedDescriptionAsync(
            string normalizedDescription, CancellationToken cancellationToken);

        /// <summary>Indica se a despesa já gerou alguma saída ou gasto do cartão.</summary>
        Task<bool> HasChargesAsync(int id, CancellationToken cancellationToken);

        /// <summary>Indica se a cobrança da despesa já foi lançada, como saída ou como gasto do cartão.</summary>
        Task<bool> HasChargeAsync(int recurringExpenseId, int occurrenceNumber, CancellationToken cancellationToken);

        /// <exception cref="UniqueKeyException">O banco de dados recusou por violação de chave única.</exception>
        /// <exception cref="ForeignKeyException">O banco de dados recusou por violação de chave estrangeira.</exception>
        Task AddAsync(RecurringExpense entity, CancellationToken cancellationToken);

        /// <exception cref="UniqueKeyException">O banco de dados recusou por violação de chave única.</exception>
        /// <exception cref="ForeignKeyException">O banco de dados recusou por violação de chave estrangeira.</exception>
        Task UpdateAsync(RecurringExpense entity, CancellationToken cancellationToken);

        Task DeleteAsync(RecurringExpense entity, CancellationToken cancellationToken);
    }
}
