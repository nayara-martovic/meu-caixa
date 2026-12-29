using CashBox.Api.Filters;
using CashBox.Commons.Contracts;
using CashBox.Commons.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CashBox.Api.Controllers
{
    [ApiController]
    [ValidationErrorFilter]
    [Route("api/credit-cards")]
    public class CreditCardController(ICreditCardService service) : ControllerBase
    {
        [HttpGet]
        public async Task<IEnumerable<CreditCardResponse>> List(CancellationToken cancellationToken)
        {
            var entities = await service.ListAsync(cancellationToken);

            return entities.Select(CreditCardResponse.FromEntity);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType<ErrorResponse>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CreditCardResponse>> Get(int id, CancellationToken cancellationToken)
        {
            var entity = await service.GetAsync(id, cancellationToken);

            return CreditCardResponse.FromEntity(entity);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType<ErrorResponse>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ErrorResponse>(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<CreditCardResponse>> Create(
            CreditCardRequest request, CancellationToken cancellationToken)
        {
            var entity = await service.CreateAsync(request, cancellationToken);

            return CreatedAtAction(nameof(Get), new { id = entity.Id }, CreditCardResponse.FromEntity(entity));
        }

        /// <summary>Altera os dados do cartão e se ele está ativo.</summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType<ErrorResponse>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ErrorResponse>(StatusCodes.Status409Conflict)]
        [ProducesResponseType<ErrorResponse>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CreditCardResponse>> Update(
            int id, CreditCardRequest request, CancellationToken cancellationToken)
        {
            var entity = await service.UpdateAsync(id, request, cancellationToken);

            return CreditCardResponse.FromEntity(entity);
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
