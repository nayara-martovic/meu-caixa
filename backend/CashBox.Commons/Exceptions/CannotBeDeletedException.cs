namespace CashBox.Commons.Exceptions
{
    /// <summary>O registro é fixo e nunca pode ser excluído.</summary>
    public class CannotBeDeletedException(string message, string code = "CANNOT_BE_DELETED")
        : ConflictException(message, code);
}
