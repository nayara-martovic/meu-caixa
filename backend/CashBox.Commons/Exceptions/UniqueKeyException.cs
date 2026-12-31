namespace CashBox.Commons.Exceptions
{
    /// <summary>O banco recusou a gravação por violação de chave única. Fields são as propriedades da chave.</summary>
    public class UniqueKeyException(
        IReadOnlyList<string> fields,
        string message = "Já existe um registro com os mesmos dados.",
        string code = "UNIQUE_KEY_VIOLATION")
        : ConflictException(message, code)
    {
        public IReadOnlyList<string> Fields { get; } = fields;
    }
}
