using CashBox.Commons.Contracts;
using CashBox.Commons.Domains;
using CashBox.Commons.Exceptions;

namespace CashBox.Commons.Interfaces.Services
{
    public interface ICreditCardService
    {
        Task<List<CreditCard>> ListAsync(CancellationToken cancellationToken);

        /// <exception cref="NotFoundException">O cartão não existe.</exception>
        Task<CreditCard> GetAsync(int id, CancellationToken cancellationToken);

        /// <exception cref="InvalidRequestException">Algum campo do request é inválido.</exception>
        /// <exception cref="AlreadyExistsException">O nome já é de outro cartão.</exception>
        /// <exception cref="UniqueKeyException">Outra gravação usou o nome ao mesmo tempo.</exception>
        Task<CreditCard> CreateAsync(CreditCardRequest request, CancellationToken cancellationToken);

        /// <exception cref="InvalidRequestException">Algum campo do request é inválido.</exception>
        /// <exception cref="NotFoundException">O cartão não existe.</exception>
        /// <exception cref="AlreadyExistsException">O nome já é de outro cartão.</exception>
        /// <exception cref="UniqueKeyException">Outra gravação usou o nome ao mesmo tempo.</exception>
        Task<CreditCard> UpdateAsync(int id, CreditCardRequest request, CancellationToken cancellationToken);

        /// <exception cref="NotFoundException">O cartão não existe.</exception>
        /// <exception cref="InUseException">Alguma despesa, saída ou gasto do cartão usa o cartão.</exception>
        Task DeleteAsync(int id, CancellationToken cancellationToken);
    }
}
