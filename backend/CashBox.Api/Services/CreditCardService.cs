using CashBox.Api.Helpers;
using CashBox.Commons.Contracts;
using CashBox.Commons.Domains;
using CashBox.Commons.Exceptions;
using CashBox.Commons.Helpers;
using CashBox.Commons.Interfaces.Repositories;
using CashBox.Commons.Interfaces.Services;

namespace CashBox.Api.Services
{
    public class CreditCardService(ICreditCardRepository repository) : ICreditCardService
    {
        public Task<List<CreditCard>> ListAsync(CancellationToken cancellationToken) =>
            repository.ListAsync(cancellationToken);

        public async Task<CreditCard> GetAsync(int id, CancellationToken cancellationToken) =>
            await repository.FindAsync(id, cancellationToken)
            ?? throw new NotFoundException("Cartão não encontrado.");

        public async Task<CreditCard> CreateAsync(CreditCardRequest request, CancellationToken cancellationToken)
        {
            RequestValidator.Validate(request);

            await ValidateNameAsync(request.Name!, null, cancellationToken);

            var entity = new CreditCard();
            Apply(request, entity);

            await repository.AddAsync(entity, cancellationToken);

            return entity;
        }

        public async Task<CreditCard> UpdateAsync(
            int id, CreditCardRequest request, CancellationToken cancellationToken)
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
                throw new InUseException("O cartão está em uso e não pode ser excluído. Em vez disso, desative-o.");
            }

            await repository.DeleteAsync(entity, cancellationToken);
        }

        /// <summary>Lança uma exceção se o nome já for de outro cartão. Sem currentId, é um cartão novo.</summary>
        private async Task ValidateNameAsync(string name, int? currentId, CancellationToken cancellationToken)
        {
            var sameName = await repository.FindByNameAsync(name.Trim(), cancellationToken);

            if (sameName is not null && sameName.Id != currentId)
            {
                throw new AlreadyExistsException(
                    $"Já existe um cartão com o nome \"{sameName.Name}\".");
            }
        }

        // Os campos obrigatórios já foram validados no CreditCardRequest.
        private static void Apply(CreditCardRequest request, CreditCard entity)
        {
            entity.Name = request.Name!.Trim();
            entity.CreditLimitCents = MoneyHelper.ToCents(request.CreditLimit!.Value);
            entity.MonthlySpendingGoalCents = MoneyHelper.ToCents(request.MonthlySpendingGoal);
            entity.ClosingDay = request.ClosingDay!.Value;
            entity.DueDay = request.DueDay!.Value;
            entity.IsActive = request.IsActive;
        }
    }
}
