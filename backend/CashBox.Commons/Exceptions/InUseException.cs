namespace CashBox.Commons.Exceptions
{
    /// <summary>O registro está em uso por outros.</summary>
    public class InUseException(string message, string code = "IN_USE")
        : ConflictException(message, code);
}
