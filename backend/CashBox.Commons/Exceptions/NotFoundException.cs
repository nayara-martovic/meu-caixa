namespace CashBox.Commons.Exceptions
{
    /// <summary>O registro pedido não existe.</summary>
    public class NotFoundException(string message, string code = "NOT_FOUND")
        : CashBoxException(message, code);
}
