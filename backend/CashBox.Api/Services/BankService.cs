using CashBox.Api.Helpers;
using CashBox.Commons.Contracts;
using CashBox.Commons.Domains;
using CashBox.Commons.Exceptions;
using CashBox.Commons.Interfaces.Repositories;
using CashBox.Commons.Interfaces.Services;

namespace CashBox.Api.Services
{
    public class BankService(IBankRepository repository) : IBankService
    {
        public Task<List<Bank>> ListAsync(CancellationToken cancellationToken) =>
            repository.ListAsync(cancellationToken);

        public async Task<Bank> GetAsync(int id, CancellationToken cancellationToken) =>
            await repository.FindAsync(id, cancellationToken)
            ?? throw new NotFoundException("Banco não encontrado.");

        public async Task<Bank> CreateAsync(BankRequest request, CancellationToken cancellationToken)
        {
            RequestValidator.Validate(request);

            await ValidateNameAsync(request.Name!, null, cancellationToken);

            var entity = new Bank();
            Apply(request, entity);

            await repository.AddAsync(entity, cancellationToken);

            return entity;
        }

        public async Task<Bank> UpdateAsync(int id, BankRequest request, CancellationToken cancellationToken)
        {
            RequestValidator.Validate(request);

            var entity = await GetAsync(id, cancellationToken);

            await ValidateNameAsync(request.Name!, id, cancellationToken);

            Apply(request, entity);
            await repository.UpdateAsync(entity, cancellationToken);

            return entity;
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken)
        {
            var entity = await GetAsync(id, cancellationToken);

            if (await repository.IsInUseAsync(entity.Id, cancellationToken))
            {
                throw new InUseException("O banco está em uso e não pode ser excluído. Em vez disso, desative-o.");
            }

            await repository.DeleteAsync(entity, cancellationToken);
        }

        /// <summary>Lança uma exceção se o nome já for de outro banco. Sem currentId, é um banco novo.</summary>
        private async Task ValidateNameAsync(string name, int? currentId, CancellationToken cancellationToken)
        {
            var sameName = await repository.FindByNameAsync(name.Trim(), cancellationToken);

            if (sameName is not null && sameName.Id != currentId)
            {
                throw new AlreadyExistsException(
                    $"Já existe um banco com o nome \"{sameName.Name}\".");
            }
        }

        private static void Apply(BankRequest request, Bank entity)
        {
            entity.Name = request.Name!.Trim();
            entity.IsActive = request.IsActive;
        }
    }
}
