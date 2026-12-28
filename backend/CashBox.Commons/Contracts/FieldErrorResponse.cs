namespace CashBox.Commons.Contracts
{
    /// <summary>Erro de um campo do request. Field é o nome do campo no JSON.</summary>
    public record FieldErrorResponse(string Field, string Message, string Code);
}
