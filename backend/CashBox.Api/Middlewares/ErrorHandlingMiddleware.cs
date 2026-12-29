using CashBox.Api.Filters;
using CashBox.Commons.Contracts;
using CashBox.Commons.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace CashBox.Api.Middlewares
{
    /// <summary>
    /// Devolve as exceções no formato ErrorResponse. O status vem da exceção base:
    /// BadRequestException, NotFoundException ou ConflictException.
    /// </summary>
    public class ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (CashBoxException exception) when (!context.Response.HasStarted)
            {
                var response = exception switch
                {
                    InvalidRequestException invalidRequestException =>
                        ValidationErrorFilterAttribute.CreateResponse(invalidRequestException),
                    FieldException fieldException => ValidationErrorFilterAttribute.CreateResponse(fieldException),
                    _ => new ErrorResponse(exception.Message, exception.Code)
                };

                await WriteAsync(context, (int)exception.StatusCode, response);
            }
            // Se a requisição foi cancelada por quem chamou, não há para quem responder.
            catch (Exception exception) when (!context.Response.HasStarted && !context.RequestAborted.IsCancellationRequested)
            {
                logger.LogError(exception, "Erro inesperado em {Method} {Path}",
                    context.Request.Method, context.Request.Path);

                await WriteAsync(context, StatusCodes.Status500InternalServerError,
                    new ErrorResponse("Ocorreu um erro inesperado.", "INTERNAL_ERROR"));
            }
        }

        private static Task WriteAsync(HttpContext context, int statusCode, ErrorResponse response)
        {
            context.Response.Clear();
            context.Response.StatusCode = statusCode;

            return context.Response.WriteAsJsonAsync(response, context.RequestAborted);
        }
    }
}
