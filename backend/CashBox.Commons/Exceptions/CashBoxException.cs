using System.Net;

namespace CashBox.Commons.Exceptions
{
    /// <summary>
    /// Base dos erros customizados. Code é o identificador do erro, enviado na resposta da API.
    /// StatusCode é o status da resposta, definido só pelas exceções base deste arquivo.
    /// </summary>
    public abstract class CashBoxException(string message, string code, HttpStatusCode statusCode)
        : Exception(message)
    {
        public string Code { get; } = code;

        public HttpStatusCode StatusCode { get; } = statusCode;
    }

    /// <summary>Base dos erros 400: os dados enviados não podem ser usados.</summary>
    public class BadRequestException(string message, string code = "BAD_REQUEST")
        : CashBoxException(message, code, HttpStatusCode.BadRequest);

    /// <summary>Base dos erros 404: o registro pedido não existe.</summary>
    public class NotFoundException(string message, string code = "NOT_FOUND")
        : CashBoxException(message, code, HttpStatusCode.NotFound);

    /// <summary>Base dos erros 409: a operação não é permitida no estado atual dos dados.</summary>
    public class ConflictException(string message, string code = "CONFLICT")
        : CashBoxException(message, code, HttpStatusCode.Conflict);
}
