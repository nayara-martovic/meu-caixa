namespace CashBox.Commons.Exceptions
{
    /// <summary>O valor informado não pode ser usado.</summary>
    public class InvalidValueException(string message, string field, string code = "INVALID_VALUE")
        : FieldException(message, field, code);
}
