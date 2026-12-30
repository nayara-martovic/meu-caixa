namespace CashBox.Commons.Exceptions
{
    /// <summary>O campo aponta para um registro que não existe.</summary>
    public class ReferenceNotFoundException(string message, string field, string code = "REFERENCE_NOT_FOUND")
        : FieldException(message, field, code);
}