using System.ComponentModel.DataAnnotations;

namespace CashBox.Commons.Contracts
{
    /// <summary>Dados para cadastrar ou alterar um cartão de crédito.</summary>
    public class CreditCardRequest
    {
        [Required(ErrorMessage = "REQUIRED|Informe o nome.")]
        [StringLength(60, ErrorMessage = "TOO_LONG|O nome pode ter até 60 caracteres.")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "REQUIRED|Informe o limite do cartão.")]
        [Range(0L, long.MaxValue, ErrorMessage = "OUT_OF_RANGE|O limite do cartão não pode ser negativo.")]
        public long? CreditLimitCents { get; set; }

        /// <summary>Vazio = sem meta.</summary>
        [Range(0L, long.MaxValue, ErrorMessage = "OUT_OF_RANGE|A meta de gasto mensal não pode ser negativa.")]
        public long? MonthlySpendingGoalCents { get; set; }

        [Required(ErrorMessage = "REQUIRED|Informe o dia do fechamento.")]
        [Range(1, 31, ErrorMessage = "OUT_OF_RANGE|O dia do fechamento deve ser de 1 a 31.")]
        public int? ClosingDay { get; set; }

        [Required(ErrorMessage = "REQUIRED|Informe o dia do vencimento.")]
        [Range(1, 31, ErrorMessage = "OUT_OF_RANGE|O dia do vencimento deve ser de 1 a 31.")]
        public int? DueDay { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
