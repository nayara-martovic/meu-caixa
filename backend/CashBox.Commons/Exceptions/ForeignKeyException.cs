namespace CashBox.Commons.Exceptions
{
    /// <summary>O banco recusou a gravação por violação de chave estrangeira: um registro vinculado não existe.</summary>
    public class ForeignKeyException(
        string message = "Um dos registros vinculados não existe.",
        string code = "FOREIGN_KEY_VIOLATION")
        : ConflictException(message, code);
}