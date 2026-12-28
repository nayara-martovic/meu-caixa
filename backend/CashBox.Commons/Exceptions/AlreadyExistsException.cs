namespace CashBox.Commons.Exceptions
{
    /// <summary>Já existe um registro com o valor informado.</summary>
    public class AlreadyExistsException(string message, string field, string code = "ALREADY_EXISTS")
        : FieldException(message, field, code);
}
