using CashBox.Commons.Contracts;

namespace CashBox.Commons.Exceptions
{
    /// <summary>O request tem um ou mais campos inválidos. Errors tem um item por erro, com o nome do campo no JSON.</summary>
    public class InvalidRequestException(
        IReadOnlyList<FieldErrorResponse> errors,
        string message = "Existem campos inválidos.",
        string code = "VALIDATION_ERROR")
        : BadRequestException(message, code)
    {
        public IReadOnlyList<FieldErrorResponse> Errors { get; } = errors;
    }
}