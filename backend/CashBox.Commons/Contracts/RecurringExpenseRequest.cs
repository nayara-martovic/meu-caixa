using System.ComponentModel.DataAnnotations;
using CashBox.Commons.Enums;
using CashBox.Commons.Helpers;

namespace CashBox.Commons.Contracts
{
    /// <summary>Dados para cadastrar ou alterar uma despesa.</summary>
    public class RecurringExpenseRequest : IValidatableObject
    {
        [Required(ErrorMessage = "REQUIRED|Informe a descrição.")]
        [StringLength(120, ErrorMessage = "TOO_LONG|A descrição pode ter até 120 caracteres.")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "REQUIRED|Informe o tipo da despesa.")]
        [EnumDataType(typeof(RecurringExpenseType), ErrorMessage = "INVALID_VALUE|Tipo da despesa inválido.")]
        public RecurringExpenseType? Type { get; set; }

        public bool IsVariableAmount { get; set; }

        [Required(ErrorMessage = "REQUIRED|Informe a data de início.")]
        public DateOnly? StartDate { get; set; }

        public DateOnly? EndDate { get; set; }

        [Required(ErrorMessage = "REQUIRED|Informe o dia da cobrança.")]
        [Range(1, 31, ErrorMessage = "OUT_OF_RANGE|O dia da cobrança deve ser de 1 a 31.")]
        public int? BillingDay { get; set; }

        [Required(ErrorMessage = "REQUIRED|Informe a forma de pagamento.")]
        [EnumDataType(typeof(PaymentMethod), ErrorMessage = "INVALID_VALUE|Forma de pagamento inválida.")]
        public PaymentMethod? PaymentMethod { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "OUT_OF_RANGE|A quantidade de parcelas deve ser 1 ou mais.")]
        public int? InstallmentCount { get; set; }

        [Range(typeof(decimal), MoneyHelper.MinValue, MoneyHelper.MaxValue, ParseLimitsInInvariantCulture = true,
            ErrorMessage = "OUT_OF_RANGE|O valor da parcela deve ser de 0,01 a 999.999.999.999,99.")]
        public decimal? InstallmentAmount { get; set; }

        /// <summary>Obrigatório sem parcelas. Com parcelas, é ignorado e calculado pela aplicação.</summary>
        [Range(typeof(decimal), MoneyHelper.MinValue, MoneyHelper.MaxValue, ParseLimitsInInvariantCulture = true,
            ErrorMessage = "OUT_OF_RANGE|O valor deve ser de 0,01 a 999.999.999.999,99.")]
        public decimal? Amount { get; set; }

        [Required(ErrorMessage = "REQUIRED|Informe a categoria.")]
        public string? CategoryId { get; set; }

        public int? CreditCardId { get; set; }

        public int? BankId { get; set; }

        public bool IsActive { get; set; } = true;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (EndDate < StartDate)
            {
                yield return new ValidationResult(
                    "INVALID_VALUE|A data de fim não pode ser anterior à data de início.", [nameof(EndDate)]);
            }

            if (InstallmentCount is null != InstallmentAmount is null)
            {
                yield return new ValidationResult(
                    "REQUIRED|Informe a quantidade e o valor das parcelas juntos, ou deixe os dois vazios.",
                    [nameof(InstallmentCount), nameof(InstallmentAmount)]);
            }
            else if (InstallmentCount is null && Type == RecurringExpenseType.Installment)
            {
                yield return new ValidationResult(
                    "REQUIRED|A despesa parcelada precisa da quantidade e do valor das parcelas.",
                    [nameof(InstallmentCount), nameof(InstallmentAmount)]);
            }
            else if (InstallmentCount is null && Amount is null)
            {
                yield return new ValidationResult("REQUIRED|Informe o valor.", [nameof(Amount)]);
            }
            else if (InstallmentAmount * InstallmentCount > MoneyHelper.MaxAmount)
            {
                yield return new ValidationResult(
                    "OUT_OF_RANGE|O valor total das parcelas pode ser até 999.999.999.999,99.", [nameof(InstallmentAmount)]);
            }

            var isCredit = PaymentMethod == Enums.PaymentMethod.Credit;

            if (isCredit && CreditCardId is null)
            {
                yield return new ValidationResult("REQUIRED|Informe o cartão.", [nameof(CreditCardId)]);
            }

            if (!isCredit && CreditCardId is not null)
            {
                yield return new ValidationResult(
                    "INVALID_VALUE|O cartão só pode ser informado no pagamento com crédito.", [nameof(CreditCardId)]);
            }

            if (BankId is not null && (isCredit || PaymentMethod == Enums.PaymentMethod.Cash))
            {
                yield return new ValidationResult(
                    "INVALID_VALUE|O banco não pode ser informado no pagamento com crédito ou dinheiro.", [nameof(BankId)]);
            }
        }
    }
}
