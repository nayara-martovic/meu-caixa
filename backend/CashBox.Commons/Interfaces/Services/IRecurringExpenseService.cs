using CashBox.Commons.Contracts;
using CashBox.Commons.Domains;
using CashBox.Commons.Enums;
using CashBox.Commons.Exceptions;

namespace CashBox.Commons.Interfaces.Services
{
    public interface IRecurringExpenseService
    {
        /// <summary>Lista em ordem de descrição. Cada filtro é opcional: sem nenhum, traz todas as despesas.</summary>
        Task<List<RecurringExpense>> ListAsync(
            PaymentMethod? paymentMethod, RecurringExpenseType? type, CancellationToken cancellationToken);

        /// <exception cref="NotFoundException">A despesa não existe.</exception>
        Task<RecurringExpense> GetAsync(int id, CancellationToken cancellationToken);

        /// <exception cref="InvalidRequestException">Algum campo do request é inválido.</exception>
        /// <exception cref="AlreadyExistsException">A descrição já é de outra despesa.</exception>
        /// <exception cref="ReferenceNotFoundException">A categoria, o cartão ou o banco informado não existe.</exception>
        /// <exception cref="UniqueKeyException">Outra gravação usou a descrição ao mesmo tempo.</exception>
        /// <exception cref="ForeignKeyException">A categoria, o cartão ou o banco foi excluído ao mesmo tempo.</exception>
        Task<RecurringExpense> CreateAsync(RecurringExpenseRequest request, CancellationToken cancellationToken);

        /// <exception cref="InvalidRequestException">Algum campo do request é inválido.</exception>
        /// <exception cref="NotFoundException">A despesa não existe.</exception>
        /// <exception cref="AlreadyExistsException">A descrição já é de outra despesa.</exception>
        /// <exception cref="ReferenceNotFoundException">A categoria, o cartão ou o banco informado não existe.</exception>
        /// <exception cref="UniqueKeyException">Outra gravação usou a descrição ao mesmo tempo.</exception>
        /// <exception cref="ForeignKeyException">A categoria, o cartão ou o banco foi excluído ao mesmo tempo.</exception>
        Task<RecurringExpense> UpdateAsync(
            int id, RecurringExpenseRequest request, CancellationToken cancellationToken);

        /// <exception cref="NotFoundException">A despesa não existe.</exception>
        /// <exception cref="InUseException">A despesa já gerou alguma saída ou gasto do cartão.</exception>
        Task DeleteAsync(int id, CancellationToken cancellationToken);
    }
}
