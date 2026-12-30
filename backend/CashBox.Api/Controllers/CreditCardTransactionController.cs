using CashBox.Api.Filters;
using CashBox.Commons.Contracts;
using CashBox.Commons.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CashBox.Api.Controllers
{
    [ApiController]
    [ValidationErrorFilter]
    [Route("api/credit-cards/{creditCardId:int}/transactions")]
    public class CreditCardTransactionController(ICreditCardTransactionService service) : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType<ErrorResponse>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<CreditCardTransactionResponse>>> List(
            int creditCardId, CancellationToken cancellationToken)
        {
            var entities = await service.ListAsync(creditCardId, cancellationToken);

            return Ok(entities.Select(CreditCardTransactionResponse.FromEntity));
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType<ErrorResponse>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CreditCardTransactionResponse>> Get(
            int creditCardId, int id, CancellationToken cancellationToken)
        {
            var entity = await service.GetAsync(creditCardId, id, cancellationToken);

            return CreditCardTransactionResponse.FromEntity(entity);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType<ErrorResponse>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ErrorResponse>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ErrorResponse>(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<CreditCardTransactionResponse>> Create(
            int creditCardId, CreditCardTransactionRequest request, CancellationToken cancellationToken)
        {
            var entity = await service.CreateAsync(creditCardId, request, cancellationToken);

            return CreatedAtAction(
                nameof(Get), new { creditCardId, id = entity.Id }, CreditCardTransactionResponse.FromEntity(entity));
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType<ErrorResponse>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ErrorResponse>(StatusCodes.Status409Conflict)]
        [ProducesResponseType<ErrorResponse>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CreditCardTransactionResponse>> Update(
            int creditCardId, int id, CreditCardTransactionRequest request, CancellationToken cancellationToken)
        {
            var entity = await service.UpdateAsync(creditCardId, id, request, cancellationToken);

            return CreditCardTransactionResponse.FromEntity(entity);
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType<ErrorResponse>(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(
            int creditCardId, int id, CancellationToken cancellationToken)
        {
            await service.DeleteAsync(creditCardId, id, cancellationToken);

            return NoContent();
        }
    }
}
