namespace CashBox.Commons.Exceptions
{
    /// <summary>Já existe um registro com o valor informado.</summary>
    public class AlreadyExistsException(string message, string code = "ALREADY_EXISTS")
        : BadRequestException(message, code);
}
