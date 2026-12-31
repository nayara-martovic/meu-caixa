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
    public class CreditCardTransactionService(
        ICreditCardTransactionRepository repository,
        ICreditCardRepository creditCardRepository,
        ICategoryRepository categoryRepository,
        IRecurringExpenseRepository recurringExpenseRepository) : ICreditCardTransactionService
    {
        public async Task<List<CreditCardTransaction>> ListAsync(
            int creditCardId, CancellationToken cancellationToken)
        {
            await ValidateCreditCardAsync(creditCardId, cancellationToken);

            return await repository.ListAsync(creditCardId, cancellationToken);
        }

        public async Task<CreditCardTransaction> GetAsync(
            int creditCardId, int id, CancellationToken cancellationToken) =>
            await repository.FindAsync(creditCardId, id, cancellationToken)
            ?? throw new NotFoundException("Gasto do cartão não encontrado.");

        public async Task<CreditCardTransaction> CreateAsync(
            int creditCardId, CreditCardTransactionRequest request, CancellationToken cancellationToken)
        {
            RequestValidator.Validate(request);

            await ValidateCreditCardAsync(creditCardId, cancellationToken);
            await ValidateCategoryAsync(request, cancellationToken);
            await ValidateRecurringExpenseAsync(request, null, cancellationToken);

            var entity = new CreditCardTransaction { CreditCardId = creditCardId };
            Apply(request, entity);

            await repository.AddAsync(entity, cancellationToken);

            return entity;
        }

        public async Task<CreditCardTransaction> UpdateAsync(
            int creditCardId, int id, CreditCardTransactionRequest request, CancellationToken cancellationToken)
        {
            RequestValidator.Validate(request);

            var entity = await GetAsync(creditCardId, id, cancellationToken);

            await ValidateCategoryAsync(request, cancellationToken);
            await ValidateRecurringExpenseAsync(request, entity, cancellationToken);

            Apply(request, entity);
            await repository.UpdateAsync(entity, cancellationToken);

            return entity;
        }

        public async Task DeleteAsync(int creditCardId, int id, CancellationToken cancellationToken)
        {
            var entity = await GetAsync(creditCardId, id, cancellationToken);

            await repository.DeleteAsync(entity, cancellationToken);
        }

        /// <summary>Lança uma exceção se o cartão da rota não existir.</summary>
        private async Task ValidateCreditCardAsync(int creditCardId, CancellationToken cancellationToken)
        {
            if (!await creditCardRepository.ExistsAsync(creditCardId, cancellationToken))
            {
                throw new NotFoundException("Cartão não encontrado.");
            }
        }

        /// <summary>Lança uma exceção se a categoria não existir.</summary>
        private async Task ValidateCategoryAsync(
            CreditCardTransactionRequest request, CancellationToken cancellationToken)
        {
            if (!await categoryRepository.ExistsAsync(request.CategoryId!, cancellationToken))
            {
                throw new ReferenceNotFoundException("Categoria não encontrada.", nameof(request.CategoryId));
            }
        }

        /// <summary>
        /// Lança uma exceção se a despesa não puder ser usada ou se a cobrança já tiver sido lançada.
        /// Sem current, é um gasto novo.
        /// </summary>
        private async Task ValidateRecurringExpenseAsync(
            CreditCardTransactionRequest request, CreditCardTransaction? current, CancellationToken cancellationToken)
        {
            if (request.RecurringExpenseId is not int recurringExpenseId
                || request.OccurrenceNumber is not int occurrenceNumber)
            {
                return;
            }

            // Se o vínculo não mudou, a despesa pode ter trocado de forma de pagamento depois da cobrança.
            if (recurringExpenseId != current?.RecurringExpenseId)
            {
                var recurringExpense = await recurringExpenseRepository.FindAsync(recurringExpenseId, cancellationToken)
                    ?? throw new ReferenceNotFoundException(
                        "Despesa não encontrada.", nameof(request.RecurringExpenseId));

                if (recurringExpense.PaymentMethod != PaymentMethod.Credit)
                {
                    throw new InvalidValueException(
                        "A despesa precisa ter o crédito como forma de pagamento.", nameof(request.RecurringExpenseId));
                }
            }
            else if (occurrenceNumber == current.OccurrenceNumber)
            {
                return;
            }

            // Confere as duas tabelas, para não contar o gasto duas vezes.
            if (await recurringExpenseRepository.HasChargeAsync(recurringExpenseId, occurrenceNumber, cancellationToken))
            {
                throw new AlreadyExistsException($"A cobrança {occurrenceNumber} dessa despesa já foi lançada.");
            }
        }

        // Os campos obrigatórios já foram validados no CreditCardTransactionRequest.
        private static void Apply(CreditCardTransactionRequest request, CreditCardTransaction entity)
        {
            entity.CategoryId = request.CategoryId!;
            entity.Description = request.Description!.Trim();
            entity.Date = request.Date!.Value;
            entity.OriginalAmountCents = MoneyHelper.ToCents(request.OriginalAmount!.Value);
            entity.DiscountCents = MoneyHelper.ToCents(request.Discount);
            entity.StatementMonth = request.StatementMonth!;
            entity.RecurringExpenseId = request.RecurringExpenseId;
            entity.OccurrenceNumber = request.OccurrenceNumber;
            entity.Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim();
        }
    }
}
