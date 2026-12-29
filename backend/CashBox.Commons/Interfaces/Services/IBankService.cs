using CashBox.Commons.Contracts;
using CashBox.Commons.Domains;
using CashBox.Commons.Exceptions;

namespace CashBox.Commons.Interfaces.Services
{
    public interface IBankService
    {
        Task<List<Bank>> ListAsync(CancellationToken cancellationToken);

        /// <exception cref="NotFoundException">O banco não existe.</exception>
        Task<Bank> GetAsync(int id, CancellationToken cancellationToken);

        /// <exception cref="InvalidRequestException">Algum campo do request é inválido.</exception>
        /// <exception cref="AlreadyExistsException">O nome já é de outro banco.</exception>
        /// <exception cref="UniqueKeyException">Outra gravação usou o nome ao mesmo tempo.</exception>
        Task<Bank> CreateAsync(BankRequest request, CancellationToken cancellationToken);

        /// <exception cref="InvalidRequestException">Algum campo do request é inválido.</exception>
        /// <exception cref="NotFoundException">O banco não existe.</exception>
        /// <exception cref="AlreadyExistsException">O nome já é de outro banco.</exception>
        /// <exception cref="UniqueKeyException">Outra gravação usou o nome ao mesmo tempo.</exception>
        Task<Bank> UpdateAsync(int id, BankRequest request, CancellationToken cancellationToken);

        /// <exception cref="NotFoundException">O banco não existe.</exception>
        /// <exception cref="InUseException">Alguma despesa, saída ou entrada usa o banco.</exception>
        Task DeleteAsync(int id, CancellationToken cancellationToken);
    }
}
