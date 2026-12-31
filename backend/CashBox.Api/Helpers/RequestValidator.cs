using System.ComponentModel.DataAnnotations;
using CashBox.Api.Filters;
using CashBox.Commons.Contracts;
using CashBox.Commons.Exceptions;

namespace CashBox.Api.Helpers
{
    /// <summary>
    /// Executa na service as validações escritas no request: os atributos, como [Required],
    /// e o método Validate, se houver.
    /// </summary>
    public static class RequestValidator
    {
        /// <exception cref="InvalidRequestException">Algum campo do request é inválido.</exception>
        public static void Validate(object request)
        {
            var results = new List<ValidationResult>();

            if (Validator.TryValidateObject(
                request, new ValidationContext(request), results, validateAllProperties: true))
            {
                return;
            }

            throw new InvalidRequestException([.. results.SelectMany(CreateErrors)]);
        }

        /// <summary>Um item por campo, porque uma validação pode citar mais de um.</summary>
        private static IEnumerable<FieldErrorResponse> CreateErrors(ValidationResult result) =>
            result.MemberNames
                .DefaultIfEmpty(string.Empty)
                .Select(x => ValidationErrorFilterAttribute.CreateFieldError(x, result.ErrorMessage ?? string.Empty));
    }
}