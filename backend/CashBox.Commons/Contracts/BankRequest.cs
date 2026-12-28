using System.ComponentModel.DataAnnotations;

namespace CashBox.Commons.Contracts
{
    /// <summary>Dados para cadastrar ou alterar um banco.</summary>
    public class BankRequest
    {
        [Required(ErrorMessage = "REQUIRED|Informe o nome.")]
        [StringLength(60, ErrorMessage = "TOO_LONG|O nome pode ter até 60 caracteres.")]
        public string? Name { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
