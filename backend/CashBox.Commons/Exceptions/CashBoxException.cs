namespace CashBox.Commons.Exceptions
{
    /// <summary>Base dos erros customizados. Code é o identificador do erro, enviado na resposta da API.</summary>
    public abstract class CashBoxException(string message, string code) : Exception(message)
    {
        public string Code { get; } = code;
    }
}
