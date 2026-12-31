using CashBox.Api.Filters;
using CashBox.Commons.Contracts;
using CashBox.Commons.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CashBox.Api.Controllers
{
    [ApiController]
    [ValidationErrorFilter]
    [Route("api/expenses")]
    public class ExpenseController(IExpenseService service) : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ExpenseResponse>>> List(CancellationToken cancellationToken)
        {
            var entities = await service.ListAsync(cancellationToken);

            return Ok(entities.Select(ExpenseResponse.FromEntity));
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType<ErrorResponse>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ExpenseResponse>> Get(int id, CancellationToken cancellationToken)
        {
            var entity = await service.GetAsync(id, cancellationToken);

            return ExpenseResponse.FromEntity(entity);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType<ErrorResponse>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ErrorResponse>(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ExpenseResponse>> Create(
            ExpenseRequest request, CancellationToken cancellationToken)
        {
            var entity = await service.CreateAsync(request, cancellationToken);

            return CreatedAtAction(nameof(Get), new { id = entity.Id }, ExpenseResponse.FromEntity(entity));
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType<ErrorResponse>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ErrorResponse>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ErrorResponse>(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ExpenseResponse>> Update(
            int id, ExpenseRequest request, CancellationToken cancellationToken)
        {
            var entity = await service.UpdateAsync(id, request, cancellationToken);

            return ExpenseResponse.FromEntity(entity);
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType<ErrorResponse>(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            await service.DeleteAsync(id, cancellationToken);

            return NoContent();
        }
    }
}
