using System.ComponentModel.DataAnnotations;
using CashBox.Commons.Helpers;

namespace CashBox.Commons.Contracts
{
    /// <summary>Dados para cadastrar ou alterar um gasto do cartão. O cartão vem na rota.</summary>
    public class CreditCardTransactionRequest : IValidatableObject
    {
        [Required(ErrorMessage = "REQUIRED|Informe a categoria.")]
        public string? CategoryId { get; set; }

        [Required(ErrorMessage = "REQUIRED|Informe a descrição.")]
        [StringLength(120, ErrorMessage = "TOO_LONG|A descrição pode ter até 120 caracteres.")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "REQUIRED|Informe a data.")]
        public DateOnly? Date { get; set; }

        /// <summary>Valor sem desconto.</summary>
        [Required(ErrorMessage = "REQUIRED|Informe o valor.")]
        [Range(typeof(decimal), MoneyHelper.MinValue, MoneyHelper.MaxValue, ParseLimitsInInvariantCulture = true,
            ErrorMessage = "OUT_OF_RANGE|O valor deve ser de 0,01 a 999.999.999.999,99.")]
        public decimal? OriginalAmount { get; set; }

        /// <summary>Desconto em reais, não em porcentagem.</summary>
        [Range(typeof(decimal), "0", MoneyHelper.MaxValue, ParseLimitsInInvariantCulture = true,
            ErrorMessage = "OUT_OF_RANGE|O desconto deve ser de 0 a 999.999.999.999,99.")]
        public decimal Discount { get; set; }

        /// <summary>Mês em que a fatura vence, no formato AAAA-MM.</summary>
        [Required(ErrorMessage = "REQUIRED|Informe o mês da fatura.")]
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

            if (RecurringExpenseId is null != OccurrenceNumber is null)
            {
                yield return new ValidationResult(
                    "REQUIRED|Informe a despesa e o número da cobrança juntos, ou deixe os dois vazios.",
                    [nameof(RecurringExpenseId), nameof(OccurrenceNumber)]);
            }
        }
    }
}
