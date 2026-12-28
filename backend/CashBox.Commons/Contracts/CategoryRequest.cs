using System.ComponentModel.DataAnnotations;

namespace CashBox.Commons.Contracts
{
    /// <summary>Dados para cadastrar ou alterar uma categoria. O Id é gerado a partir do nome.</summary>
    public class CategoryRequest
    {
        [Required(ErrorMessage = "REQUIRED|Informe o nome.")]
        [StringLength(15, ErrorMessage = "TOO_LONG|O nome pode ter até 15 caracteres.")]
        public string? Name { get; set; }

        [StringLength(500, ErrorMessage = "TOO_LONG|A observação pode ter até 500 caracteres.")]
        public string? Notes { get; set; }
    }
}
