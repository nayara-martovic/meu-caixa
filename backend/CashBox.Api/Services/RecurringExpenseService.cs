using System.Globalization;
using System.Text;
using CashBox.Api.Helpers;
using CashBox.Commons.Contracts;
using CashBox.Commons.Domains;
using CashBox.Commons.Enums;
using CashBox.Commons.Exceptions;
using CashBox.Commons.Helpers;
using CashBox.Commons.Interfaces.Repositories;
using CashBox.Commons.Interfaces.Services;

namespace CashBox.Api.Services
{
    public class RecurringExpenseService(
        IRecurringExpenseRepository repository,
        ICategoryRepository categoryRepository,
        ICreditCardRepository creditCardRepository,
        IBankRepository bankRepository) : IRecurringExpenseService
    {
        public Task<List<RecurringExpense>> ListAsync(
            PaymentMethod? paymentMethod, RecurringExpenseType? type, CancellationToken cancellationToken) =>
            repository.ListAsync(paymentMethod, type, cancellationToken);

        public async Task<RecurringExpense> GetAsync(int id, CancellationToken cancellationToken) =>
            await repository.FindAsync(id, cancellationToken)
            ?? throw new NotFoundException("Despesa não encontrada.");

        public async Task<RecurringExpense> CreateAsync(
            RecurringExpenseRequest request, CancellationToken cancellationToken)
        {
            RequestValidator.Validate(request);

            await ValidateDescriptionAsync(request.Description!, null, cancellationToken);
            await ValidateReferencesAsync(request, cancellationToken);

            var entity = new RecurringExpense();
            Apply(request, entity);

            await repository.AddAsync(entity, cancellationToken);

            return entity;
        }

        public async Task<RecurringExpense> UpdateAsync(
            int id, RecurringExpenseRequest request, CancellationToken cancellationToken)
        {
            RequestValidator.Validate(request);

            var entity = await GetAsync(id, cancellationToken);

            await ValidateDescriptionAsync(request.Description!, id, cancellationToken);
            await ValidateReferencesAsync(request, cancellationToken);

            Apply(request, entity);
            await repository.UpdateAsync(entity, cancellationToken);

            return entity;
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken)
        {
            var entity = await GetAsync(id, cancellationToken);

            if (await repository.HasChargesAsync(entity.Id, cancellationToken))
            {
                throw new InUseException(
                    "A despesa já tem cobranças e não pode ser excluída. Em vez disso, desative-a.");
            }

            await repository.DeleteAsync(entity, cancellationToken);
        }

        /// <summary>Lança uma exceção se a descrição já for de outra despesa. Sem currentId, é uma despesa nova.</summary>
        private async Task ValidateDescriptionAsync(
            string description, int? currentId, CancellationToken cancellationToken)
        {
            var sameDescription = await repository.FindByNormalizedDescriptionAsync(
                NormalizeDescription(description), cancellationToken);

            if (sameDescription is not null && sameDescription.Id != currentId)
            {
                throw new AlreadyExistsException(
                    $"Já existe uma despesa com a descrição \"{sameDescription.Description}\".");
            }
        }

        /// <summary>Lança uma exceção se a categoria, o cartão ou o banco não existir.</summary>
        private async Task ValidateReferencesAsync(
            RecurringExpenseRequest request, CancellationToken cancellationToken)
        {
            if (!await categoryRepository.ExistsAsync(request.CategoryId!, cancellationToken))
            {
                throw new ReferenceNotFoundException("Categoria não encontrada.", nameof(request.CategoryId));
            }

            if (request.CreditCardId is int creditCardId
                && !await creditCardRepository.ExistsAsync(creditCardId, cancellationToken))
            {
                throw new ReferenceNotFoundException("Cartão não encontrado.", nameof(request.CreditCardId));
            }

            if (request.BankId is int bankId
                && !await bankRepository.ExistsAsync(bankId, cancellationToken))
            {
                throw new ReferenceNotFoundException("Banco não encontrado.", nameof(request.BankId));
            }
        }

        /// <summary>Em minúsculas, sem acentos e sem espaços nas pontas: "Água " vira "agua".</summary>
        private static string NormalizeDescription(string description)
        {
            // FormD separa a letra do acento, e o acento sozinho é um NonSpacingMark.
            var letters = description
                .Trim()
                .Normalize(NormalizationForm.FormD)
                .Where(x => CharUnicodeInfo.GetUnicodeCategory(x) != UnicodeCategory.NonSpacingMark)
                .ToArray();

            return new string(letters).Normalize(NormalizationForm.FormC).ToLowerInvariant();
        }

        // Os campos obrigatórios já foram validados no RecurringExpenseRequest.
        private static void Apply(RecurringExpenseRequest request, RecurringExpense entity)
        {
            entity.Description = request.Description!.Trim();
            entity.NormalizedDescription = NormalizeDescription(request.Description!);
            entity.Type = request.Type!.Value;
            entity.IsVariableAmount = request.IsVariableAmount;
            entity.StartDate = request.StartDate!.Value;
            entity.EndDate = request.EndDate;
            entity.BillingDay = request.BillingDay!.Value;
            entity.PaymentMethod = request.PaymentMethod!.Value;
            entity.InstallmentCount = request.InstallmentCount;
            entity.InstallmentAmountCents = MoneyHelper.ToCents(request.InstallmentAmount);
            entity.AmountCents = request.InstallmentCount * entity.InstallmentAmountCents
                ?? MoneyHelper.ToCents(request.Amount!.Value);
            entity.CategoryId = request.CategoryId!;
            entity.CreditCardId = request.CreditCardId;
            entity.BankId = request.BankId;
            entity.IsActive = request.IsActive;
        }
    }
}
