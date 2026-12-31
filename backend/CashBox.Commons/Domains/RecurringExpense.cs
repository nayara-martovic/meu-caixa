using CashBox.Commons.Enums;

namespace CashBox.Commons.Domains
{
    public class RecurringExpense
    {
        public int Id { get; set; }

        public string Description { get; set; } = string.Empty;

        /// <summary>Descrição em minúsculas e sem acentos, para buscar no banco sem carregar a lista.</summary>
        public string NormalizedDescription { get; set; } = string.Empty;

        public RecurringExpenseType Type { get; set; }

        public bool IsVariableAmount { get; set; }

        public DateOnly StartDate { get; set; }

        public DateOnly? EndDate { get; set; }

        public int BillingDay { get; set; }

        public PaymentMethod PaymentMethod { get; set; }

        public int? InstallmentCount { get; set; }

        public long? InstallmentAmountCents { get; set; }

        public long AmountCents { get; set; }

        public string CategoryId { get; set; } = string.Empty;

        public int? CreditCardId { get; set; }

        public int? BankId { get; set; }

        public bool IsActive { get; set; } = true;

        public Category Category { get; set; } = null!;

        public CreditCard? CreditCard { get; set; }

        public Bank? Bank { get; set; }
    }
}
