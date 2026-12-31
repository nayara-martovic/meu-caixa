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
    public class ExpenseService(
        IExpenseRepository repository,
        ICategoryRepository categoryRepository,
        IBankRepository bankRepository,
        ICreditCardRepository creditCardRepository,
        IRecurringExpenseRepository recurringExpenseRepository) : IExpenseService
    {
        public Task<List<Expense>> ListAsync(CancellationToken cancellationToken) =>
            repository.ListAsync(cancellationToken);

        public async Task<Expense> GetAsync(int id, CancellationToken cancellationToken) =>
            await repository.FindAsync(id, cancellationToken)
            ?? throw new NotFoundException("Saída não encontrada.");

        public async Task<Expense> CreateAsync(ExpenseRequest request, CancellationToken cancellationToken)
        {
            RequestValidator.Validate(request);

            await ValidateReferencesAsync(request, cancellationToken);
            await ValidateRecurringExpenseAsync(request, null, cancellationToken);

            var entity = new Expense();
            Apply(request, entity);

            await repository.AddAsync(entity, cancellationToken);

            return entity;
        }

        public async Task<Expense> UpdateAsync(
            int id, ExpenseRequest request, CancellationToken cancellationToken)
        {
            RequestValidator.Validate(request);

            var entity = await GetAsync(id, cancellationToken);

            await ValidateReferencesAsync(request, cancellationToken);
            await ValidateRecurringExpenseAsync(request, entity, cancellationToken);

            Apply(request, entity);
            await repository.UpdateAsync(entity, cancellationToken);

            return entity;
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken)
        {
            var entity = await GetAsync(id, cancellationToken);

            await repository.DeleteAsync(entity, cancellationToken);
        }

        /// <summary>Lança uma exceção se a categoria, o banco ou o cartão não existir.</summary>
        private async Task ValidateReferencesAsync(ExpenseRequest request, CancellationToken cancellationToken)
        {
            if (!await categoryRepository.ExistsAsync(request.CategoryId!, cancellationToken))
            {
                throw new ReferenceNotFoundException("Categoria não encontrada.", nameof(request.CategoryId));
            }

            if (request.BankId is int bankId && !await bankRepository.ExistsAsync(bankId, cancellationToken))
            {
                throw new ReferenceNotFoundException("Banco não encontrado.", nameof(request.BankId));
            }

            if (request.CreditCardId is int creditCardId
                && !await creditCardRepository.ExistsAsync(creditCardId, cancellationToken))
            {
                throw new ReferenceNotFoundException("Cartão não encontrado.", nameof(request.CreditCardId));
            }
        }

        /// <summary>
        /// Lança uma exceção se a despesa não puder ser usada ou se a cobrança já tiver sido lançada.
        /// Sem current, é uma saída nova.
        /// </summary>
        private async Task ValidateRecurringExpenseAsync(
            ExpenseRequest request, Expense? current, CancellationToken cancellationToken)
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

                if (recurringExpense.PaymentMethod == PaymentMethod.Credit)
                {
                    throw new InvalidValueException(
                        "Despesa no crédito deve ser cobrada nos gastos do cartão.",
                        nameof(request.RecurringExpenseId));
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

        // Os campos obrigatórios já foram validados no ExpenseRequest.
        private static void Apply(ExpenseRequest request, Expense entity)
        {
            entity.Description = request.Description!.Trim();
            entity.OriginalAmountCents = MoneyHelper.ToCents(request.OriginalAmount!.Value);
            entity.DiscountCents = MoneyHelper.ToCents(request.Discount);
            entity.Date = request.Date!.Value;
            entity.IsPaid = request.IsPaid;
            entity.PaymentMethod = request.PaymentMethod!.Value;
            entity.CategoryId = request.CategoryId!;
            entity.BankId = request.BankId;
            entity.CreditCardId = request.CreditCardId;
            entity.StatementMonth = string.IsNullOrEmpty(request.StatementMonth) ? null : request.StatementMonth;
            entity.RecurringExpenseId = request.RecurringExpenseId;
            entity.OccurrenceNumber = request.OccurrenceNumber;
            entity.Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim();
        }
    }
}
