using CashBox.Api.Filters;
using CashBox.Commons.Contracts;
using CashBox.Commons.Enums;
using CashBox.Commons.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CashBox.Api.Controllers
{
    [ApiController]
    [ValidationErrorFilter]
    [Route("api/recurring-expenses")]
    public class RecurringExpenseController(IRecurringExpenseService service) : ControllerBase
    {
        /// <summary>Lista as despesas. Pode filtrar pela forma de pagamento e pelo tipo, juntos ou separados.</summary>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType<ErrorResponse>(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<RecurringExpenseResponse>>> List(
            [FromQuery] PaymentMethod? paymentMethod,
            [FromQuery] RecurringExpenseType? type,
            CancellationToken cancellationToken)
        {
            var entities = await service.ListAsync(paymentMethod, type, cancellationToken);

            return Ok(entities.Select(RecurringExpenseResponse.FromEntity));
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType<ErrorResponse>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<RecurringExpenseResponse>> Get(int id, CancellationToken cancellationToken)
        {
            var entity = await service.GetAsync(id, cancellationToken);

            return RecurringExpenseResponse.FromEntity(entity);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType<ErrorResponse>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ErrorResponse>(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<RecurringExpenseResponse>> Create(
            RecurringExpenseRequest request, CancellationToken cancellationToken)
        {
            var entity = await service.CreateAsync(request, cancellationToken);

            return CreatedAtAction(nameof(Get), new { id = entity.Id }, RecurringExpenseResponse.FromEntity(entity));
        }

        /// <summary>Altera os dados da despesa e se ela está ativa.</summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType<ErrorResponse>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ErrorResponse>(StatusCodes.Status409Conflict)]
        [ProducesResponseType<ErrorResponse>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<RecurringExpenseResponse>> Update(
            int id, RecurringExpenseRequest request, CancellationToken cancellationToken)
        {
            var entity = await service.UpdateAsync(id, request, cancellationToken);

            return RecurringExpenseResponse.FromEntity(entity);
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType<ErrorResponse>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ErrorResponse>(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            await service.DeleteAsync(id, cancellationToken);

            return NoContent();
        }
    }
}
