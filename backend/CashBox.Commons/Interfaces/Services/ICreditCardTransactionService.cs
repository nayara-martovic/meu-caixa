using CashBox.Commons.Contracts;
using CashBox.Commons.Domains;
using CashBox.Commons.Exceptions;

namespace CashBox.Commons.Interfaces.Services
{
    public interface ICreditCardTransactionService
    {
        /// <summary>Lista os gastos do cartão, do mais recente para o mais antigo.</summary>
        /// <exception cref="NotFoundException">O cartão não existe.</exception>
        Task<List<CreditCardTransaction>> ListAsync(int creditCardId, CancellationToken cancellationToken);

        /// <exception cref="NotFoundException">O gasto não existe ou é de outro cartão.</exception>
        Task<CreditCardTransaction> GetAsync(int creditCardId, int id, CancellationToken cancellationToken);

        /// <exception cref="InvalidRequestException">Algum campo do request é inválido.</exception>
        /// <exception cref="NotFoundException">O cartão não existe.</exception>
        /// <exception cref="ReferenceNotFoundException">A categoria ou a despesa informada não existe.</exception>
        /// <exception cref="InvalidValueException">A despesa informada não é paga com crédito.</exception>
        /// <exception cref="AlreadyExistsException">A cobrança da despesa já foi lançada.</exception>
        /// <exception cref="UniqueKeyException">Outra gravação usou a mesma cobrança ao mesmo tempo.</exception>
        /// <exception cref="ForeignKeyException">O cartão, a categoria ou a despesa foi excluída ao mesmo tempo.</exception>
        Task<CreditCardTransaction> CreateAsync(
            int creditCardId, CreditCardTransactionRequest request, CancellationToken cancellationToken);

        /// <exception cref="InvalidRequestException">Algum campo do request é inválido.</exception>
        /// <exception cref="NotFoundException">O gasto não existe ou é de outro cartão.</exception>
        /// <exception cref="ReferenceNotFoundException">A categoria ou a despesa informada não existe.</exception>
        /// <exception cref="InvalidValueException">A nova despesa informada não é paga com crédito.</exception>
        /// <exception cref="AlreadyExistsException">A nova cobrança da despesa já foi lançada.</exception>
        /// <exception cref="UniqueKeyException">Outra gravação usou a mesma cobrança ao mesmo tempo.</exception>
        /// <exception cref="ForeignKeyException">O cartão, a categoria ou a despesa foi excluída ao mesmo tempo.</exception>
        Task<CreditCardTransaction> UpdateAsync(
            int creditCardId, int id, CreditCardTransactionRequest request, CancellationToken cancellationToken);

        /// <exception cref="NotFoundException">O gasto não existe ou é de outro cartão.</exception>
        Task DeleteAsync(int creditCardId, int id, CancellationToken cancellationToken);
    }
}
