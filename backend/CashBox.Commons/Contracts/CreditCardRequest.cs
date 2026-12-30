using System.ComponentModel.DataAnnotations;
using CashBox.Commons.Helpers;

namespace CashBox.Commons.Contracts
{
    /// <summary>Dados para cadastrar ou alterar um cartão de crédito.</summary>
    public class CreditCardRequest
    {
        [Required(ErrorMessage = "REQUIRED|Informe o nome.")]
        [StringLength(60, ErrorMessage = "TOO_LONG|O nome pode ter até 60 caracteres.")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "REQUIRED|Informe o limite do cartão.")]
        [Range(typeof(decimal), "0", MoneyHelper.MaxValue, ParseLimitsInInvariantCulture = true,
            ErrorMessage = "OUT_OF_RANGE|O limite do cartão deve ser de 0 a 999.999.999.999,99.")]
        public decimal? CreditLimit { get; set; }

        /// <summary>Vazio = sem meta.</summary>
        [Range(typeof(decimal), "0", MoneyHelper.MaxValue, ParseLimitsInInvariantCulture = true,
            ErrorMessage = "OUT_OF_RANGE|A meta de gasto mensal deve ser de 0 a 999.999.999.999,99.")]
        public decimal? MonthlySpendingGoal { get; set; }

        [Required(ErrorMessage = "REQUIRED|Informe o dia do fechamento.")]
        [Range(1, 31, ErrorMessage = "OUT_OF_RANGE|O dia do fechamento deve ser de 1 a 31.")]
        public int? ClosingDay { get; set; }

        [Required(ErrorMessage = "REQUIRED|Informe o dia do vencimento.")]
        [Range(1, 31, ErrorMessage = "OUT_OF_RANGE|O dia do vencimento deve ser de 1 a 31.")]
        public int? DueDay { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
