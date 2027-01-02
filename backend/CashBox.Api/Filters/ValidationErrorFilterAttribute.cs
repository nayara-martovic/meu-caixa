using System.Text.Json;
using CashBox.Commons.Contracts;
using CashBox.Commons.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;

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

                    // Sem o "|", é uma mensagem automática do ASP.NET, em inglês.
                    if (error.ErrorMessage.Contains('|'))
                    {
                        errors.Add(CreateFieldError(key, error.ErrorMessage));
                    }
                    else if (IsQueryParameter(context, key))
                    {
                        errors.Add(new FieldErrorResponse(ToJsonName(key), "Valor inválido.", "INVALID_VALUE"));
                    }
                }
            }

            context.Result = new BadRequestObjectResult(errors.Count > 0
                ? CreateResponse(errors)
                : new ErrorResponse("O corpo da requisição é inválido.", "INVALID_REQUEST_BODY"));
        }

        /// <summary>Separa o "CODE|Mensagem" de uma validação. Sem o código, usa INVALID_VALUE.</summary>
        public static FieldErrorResponse CreateFieldError(string field, string errorMessage)
        {
            var parts = errorMessage.Split('|', 2);

            return parts.Length == 2
                ? new FieldErrorResponse(ToJsonName(field), parts[1], parts[0])
                : new FieldErrorResponse(ToJsonName(field), errorMessage, "INVALID_VALUE");
        }

        /// <summary>Monta a mesma resposta para um erro de campo lançado pela service.</summary>
        public static ErrorResponse CreateResponse(FieldException exception) =>
            CreateResponse([new FieldErrorResponse(ToJsonName(exception.Field), exception.Message, exception.Code)]);

        /// <summary>Monta a mesma resposta para os erros do request encontrados na service.</summary>
        public static ErrorResponse CreateResponse(InvalidRequestException exception) =>
            new(exception.Message, exception.Code, exception.Errors);

        private static ErrorResponse CreateResponse(IReadOnlyList<FieldErrorResponse> errors) =>
            new("Existem campos inválidos.", "VALIDATION_ERROR", errors);

        /// <summary>Indica se o campo vem do endereço, como em "?paymentMethod=Credit".</summary>
        private static bool IsQueryParameter(ActionExecutingContext context, string name) =>
            context.ActionDescriptor.Parameters.Any(x =>
                x.Name == name && x.BindingInfo?.BindingSource == BindingSource.Query);

        private static string ToJsonName(string name) => JsonNamingPolicy.CamelCase.ConvertName(name);
    }
}
