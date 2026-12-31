using CashBox.Commons.Contracts;
using CashBox.Commons.Domains;
using CashBox.Commons.Exceptions;

namespace CashBox.Commons.Interfaces.Services
{
    public interface IExpenseService
    {
        /// <summary>Lista as saídas, da mais recente para a mais antiga.</summary>
        Task<List<Expense>> ListAsync(CancellationToken cancellationToken);

        /// <exception cref="NotFoundException">A saída não existe.</exception>
        Task<Expense> GetAsync(int id, CancellationToken cancellationToken);

        /// <exception cref="InvalidRequestException">Algum campo do request é inválido.</exception>
        /// <exception cref="ReferenceNotFoundException">A categoria, o banco, o cartão ou a despesa não existe.</exception>
        /// <exception cref="InvalidValueException">A despesa informada é paga com crédito.</exception>
        /// <exception cref="AlreadyExistsException">A cobrança da despesa já foi lançada.</exception>
        /// <exception cref="UniqueKeyException">Outra gravação usou a mesma cobrança ao mesmo tempo.</exception>
        /// <exception cref="ForeignKeyException">Um dos vínculos foi excluído ao mesmo tempo.</exception>
        Task<Expense> CreateAsync(ExpenseRequest request, CancellationToken cancellationToken);

        /// <exception cref="InvalidRequestException">Algum campo do request é inválido.</exception>
        /// <exception cref="NotFoundException">A saída não existe.</exception>
        /// <exception cref="ReferenceNotFoundException">A categoria, o banco, o cartão ou a despesa não existe.</exception>
        /// <exception cref="InvalidValueException">A nova despesa informada é paga com crédito.</exception>
        /// <exception cref="AlreadyExistsException">A nova cobrança da despesa já foi lançada.</exception>
        /// <exception cref="UniqueKeyException">Outra gravação usou a mesma cobrança ao mesmo tempo.</exception>
        /// <exception cref="ForeignKeyException">Um dos vínculos foi excluído ao mesmo tempo.</exception>
        Task<Expense> UpdateAsync(int id, ExpenseRequest request, CancellationToken cancellationToken);

        /// <exception cref="NotFoundException">A saída não existe.</exception>
        Task DeleteAsync(int id, CancellationToken cancellationToken);
    }
}
