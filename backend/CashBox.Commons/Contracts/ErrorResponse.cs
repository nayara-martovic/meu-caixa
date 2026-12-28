using System.Text.Json.Serialization;

namespace CashBox.Commons.Contracts
{
    /// <summary>Formato padrão dos erros da API. Errors só é enviado quando há campos inválidos.</summary>
    public record ErrorResponse(
        string Message,
        string Code,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        IReadOnlyList<FieldErrorResponse>? Errors = null);
}
