using System.ComponentModel.DataAnnotations;
using CashBox.Commons.Enums;
using CashBox.Commons.Helpers;

namespace CashBox.Commons.Contracts
{
    /// <summary>Dados para cadastrar ou alterar uma saída.</summary>
    public class ExpenseRequest : IValidatableObject
    {
        /// <summary>Categoria fixa do pagamento de fatura.</summary>
        private const string StatementCategoryId = "cartao-fatura";

        [Required(ErrorMessage = "REQUIRED|Informe a descrição.")]
        [StringLength(120, ErrorMessage = "TOO_LONG|A descrição pode ter até 120 caracteres.")]
        public string? Description { get; set; }

        /// <summary>Valor sem desconto.</summary>
        [Required(ErrorMessage = "REQUIRED|Informe o valor.")]
        [Range(typeof(decimal), MoneyHelper.MinValue, MoneyHelper.MaxValue, ParseLimitsInInvariantCulture = true,
            ErrorMessage = "OUT_OF_RANGE|O valor deve ser de 0,01 a 999.999.999.999,99.")]
        public decimal? OriginalAmount { get; set; }

        /// <summary>Desconto em reais, não em porcentagem.</summary>
        [Range(typeof(decimal), "0", MoneyHelper.MaxValue, ParseLimitsInInvariantCulture = true,
            ErrorMessage = "OUT_OF_RANGE|O desconto deve ser de 0 a 999.999.999.999,99.")]
        public decimal Discount { get; set; }

        [Required(ErrorMessage = "REQUIRED|Informe a data.")]
        public DateOnly? Date { get; set; }

        public bool IsPaid { get; set; }

        /// <summary>Não aceita Credit: gasto no crédito é cadastrado nos gastos do cartão.</summary>
        [Required(ErrorMessage = "REQUIRED|Informe a forma de pagamento.")]
        [EnumDataType(typeof(PaymentMethod), ErrorMessage = "INVALID_VALUE|Forma de pagamento inválida.")]
        public PaymentMethod? PaymentMethod { get; set; }

        [Required(ErrorMessage = "REQUIRED|Informe a categoria.")]
        public string? CategoryId { get; set; }

        /// <summary>Banco de onde saiu. Vazio quando o pagamento é em dinheiro.</summary>
        public int? BankId { get; set; }

        /// <summary>Só no pagamento de fatura.</summary>
        public int? CreditCardId { get; set; }

        /// <summary>Só no pagamento de fatura. Mês em que a fatura vence, no formato AAAA-MM.</summary>
        [RegularExpression("[0-9]{4}-(0[1-9]|1[0-2])",
            ErrorMessage = "INVALID_VALUE|O mês da fatura deve estar no formato AAAA-MM.")]
        public string? StatementMonth { get; set; }

        /// <summary>Vazio quando é um gasto avulso.</summary>
        public int? RecurringExpenseId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "OUT_OF_RANGE|O número da cobrança deve ser 1 ou mais.")]
        public int? OccurrenceNumber { get; set; }

        [StringLength(500, ErrorMessage = "TOO_LONG|A observação pode ter até 500 caracteres.")]
        public string? Notes { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            // Compara em centavos, que é como os valores são salvos.
            if (OriginalAmount is decimal originalAmount
                && MoneyHelper.ToCents(Discount) > MoneyHelper.ToCents(originalAmount))
            {
                yield return new ValidationResult(
                    "INVALID_VALUE|O desconto não pode ser maior que o valor.", [nameof(Discount)]);
            }

            if (PaymentMethod == Enums.PaymentMethod.Credit)
            {
                yield return new ValidationResult(
                    "INVALID_VALUE|Gasto no crédito deve ser cadastrado nos gastos do cartão.",
                    [nameof(PaymentMethod)]);
            }

            if (PaymentMethod == Enums.PaymentMethod.Cash && BankId is not null)
            {
                yield return new ValidationResult(
                    "INVALID_VALUE|Pagamento em dinheiro não tem banco.", [nameof(BankId)]);
            }

            // Texto vazio conta como não preenchido, porque o RegularExpression não o recusa.
            if (CreditCardId is null != string.IsNullOrEmpty(StatementMonth))
            {
                yield return new ValidationResult(
                    "REQUIRED|Informe o cartão e o mês da fatura juntos, ou deixe os dois vazios.",
                    [nameof(CreditCardId), nameof(StatementMonth)]);
            }

            if (CreditCardId is not null && CategoryId is not null && CategoryId != StatementCategoryId)
            {
                yield return new ValidationResult(
                    $"INVALID_VALUE|O pagamento de fatura deve usar a categoria {StatementCategoryId}.",
                    [nameof(CategoryId)]);
            }

            if (RecurringExpenseId is null != OccurrenceNumber is null)
            {
                yield return new ValidationResult(
                    "REQUIRED|Informe a despesa e o número da cobrança juntos, ou deixe os dois vazios.",
                    [nameof(RecurringExpenseId), nameof(OccurrenceNumber)]);
            }
        }
    }
}
