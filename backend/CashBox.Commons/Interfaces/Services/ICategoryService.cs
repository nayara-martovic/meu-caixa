using CashBox.Commons.Contracts;
using CashBox.Commons.Domains;
using CashBox.Commons.Exceptions;

namespace CashBox.Commons.Interfaces.Services
{
    public interface ICategoryService
    {
        Task<List<Category>> ListAsync(CancellationToken cancellationToken);

        /// <exception cref="NotFoundException">A categoria não existe.</exception>
        Task<Category> GetAsync(string id, CancellationToken cancellationToken);

        /// <exception cref="InvalidRequestException">Algum campo do request é inválido.</exception>
        /// <exception cref="InvalidValueException">O nome não tem letras nem números.</exception>
        /// <exception cref="AlreadyExistsException">O nome, ou o Id gerado dele, já é de outra categoria.</exception>
        /// <exception cref="UniqueKeyException">Outra gravação usou o nome ao mesmo tempo.</exception>
        Task<Category> CreateAsync(CategoryRequest request, CancellationToken cancellationToken);

        /// <exception cref="InvalidRequestException">Algum campo do request é inválido.</exception>
        /// <exception cref="NotFoundException">A categoria não existe.</exception>
        /// <exception cref="InvalidValueException">O nome não tem letras nem números.</exception>
        /// <exception cref="AlreadyExistsException">O nome, ou o Id gerado dele, já é de outra categoria.</exception>
        /// <exception cref="UniqueKeyException">Outra gravação usou o nome ao mesmo tempo.</exception>
        Task<Category> UpdateAsync(string id, CategoryRequest request, CancellationToken cancellationToken);

        /// <exception cref="NotFoundException">A categoria não existe.</exception>
        /// <exception cref="CannotBeDeletedException">É a categoria fixa do pagamento da fatura.</exception>
        /// <exception cref="InUseException">Alguma despesa, saída ou gasto do cartão usa a categoria.</exception>
        Task DeleteAsync(string id, CancellationToken cancellationToken);
    }
}
