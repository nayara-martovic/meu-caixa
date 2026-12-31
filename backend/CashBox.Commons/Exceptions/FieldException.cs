namespace CashBox.Commons.Exceptions
{
    /// <summary>Base dos erros relacionados a um campo. Field é o nome da propriedade no request.</summary>
    public abstract class FieldException(string message, string field, string code) : BadRequestException(message, code)
    {
        public string Field { get; } = field;
    }
}
