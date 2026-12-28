using System.Text.Json;
using CashBox.Commons.Contracts;
using CashBox.Commons.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CashBox.Api.Filters
{
    /// <summary>
    /// Devolve os erros de validação do request no formato ErrorResponse.
    /// O ErrorMessage de cada validação deve ser "CODE|Mensagem".
    /// </summary>
    public class ValidationErrorFilterAttribute : ActionFilterAttribute
    {
        public ValidationErrorFilterAttribute()
        {
            // Precisa rodar antes da validação automática do [ApiController].
            Order = int.MinValue;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (context.ModelState.IsValid)
            {
                return;
            }

            var errors = new List<FieldErrorResponse>();

            foreach (var (key, entry) in context.ModelState)
            {
                foreach (var error in entry.Errors)
                {
                    if (key.StartsWith('$'))
                    {
                        // Erro ao ler o JSON. "$.campo" indica que o valor não é do tipo do campo.
                        if (key.StartsWith("$.", StringComparison.Ordinal))
                        {
                            errors.Add(new FieldErrorResponse(ToJsonName(key[2..]), "Valor inválido.", "INVALID_VALUE"));
                        }

                        continue;
                    }

                    var parts = error.ErrorMessage.Split('|', 2);

                    if (parts.Length == 2)
                    {
                        errors.Add(new FieldErrorResponse(ToJsonName(key), parts[1], parts[0]));
                    }
                }
            }

            context.Result = new BadRequestObjectResult(errors.Count > 0
                ? CreateResponse(errors)
                : new ErrorResponse("O corpo da requisição é inválido.", "INVALID_REQUEST_BODY"));
        }

        /// <summary>Monta a mesma resposta para um erro de campo lançado pela service.</summary>
        public static ErrorResponse CreateResponse(FieldException exception) =>
            CreateResponse([new FieldErrorResponse(ToJsonName(exception.Field), exception.Message, exception.Code)]);

        private static ErrorResponse CreateResponse(IReadOnlyList<FieldErrorResponse> errors) =>
            new("Existem campos inválidos.", "VALIDATION_ERROR", errors);

        private static string ToJsonName(string name) => JsonNamingPolicy.CamelCase.ConvertName(name);
    }
}
