using CashBox.Api.Filters;
using CashBox.Commons.Contracts;
using CashBox.Commons.Exceptions;
using CashBox.Commons.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CashBox.Api.Controllers
{
    [ApiController]
    [ValidationErrorFilter]
    [Route("api/categories")]
    public class CategoryController(ICategoryService service) : ControllerBase
    {
        [HttpGet]
        public async Task<IEnumerable<CategoryResponse>> List(CancellationToken cancellationToken)
        {
            var entities = await service.ListAsync(cancellationToken);

            return entities.Select(CategoryResponse.FromEntity);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType<ErrorResponse>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CategoryResponse>> Get(string id, CancellationToken cancellationToken)
        {
            try
            {
                var entity = await service.GetAsync(id, cancellationToken);

                return CategoryResponse.FromEntity(entity);
            }
            catch (NotFoundException exception)
            {
                return NotFound(new ErrorResponse(exception.Message, exception.Code));
            }
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType<ErrorResponse>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ErrorResponse>(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<CategoryResponse>> Create(
            CategoryRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = await service.CreateAsync(request, cancellationToken);

                return CreatedAtAction(nameof(Get), new { id = entity.Id }, CategoryResponse.FromEntity(entity));
            }
            catch (FieldException exception)
            {
                return BadRequest(ValidationErrorFilterAttribute.CreateResponse(exception));
            }
            catch (UniqueKeyException exception)
            {
                return Conflict(new ErrorResponse(exception.Message, exception.Code));
            }
        }

        /// <summary>Altera o nome e a observação. O Id continua o mesmo.</summary>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType<ErrorResponse>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ErrorResponse>(StatusCodes.Status409Conflict)]
        [ProducesResponseType<ErrorResponse>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CategoryResponse>> Update(
            string id, CategoryRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = await service.UpdateAsync(id, request, cancellationToken);

                return CategoryResponse.FromEntity(entity);
            }
            catch (NotFoundException exception)
            {
                return NotFound(new ErrorResponse(exception.Message, exception.Code));
            }
            catch (FieldException exception)
            {
                return BadRequest(ValidationErrorFilterAttribute.CreateResponse(exception));
            }
            catch (UniqueKeyException exception)
            {
                return Conflict(new ErrorResponse(exception.Message, exception.Code));
            }
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType<ErrorResponse>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ErrorResponse>(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Delete(string id, CancellationToken cancellationToken)
        {
            try
            {
                await service.DeleteAsync(id, cancellationToken);

                return NoContent();
            }
            catch (NotFoundException exception)
            {
                return NotFound(new ErrorResponse(exception.Message, exception.Code));
            }
            catch (CannotBeDeletedException exception)
            {
                return Conflict(new ErrorResponse(exception.Message, exception.Code));
            }
            catch (InUseException exception)
            {
                return Conflict(new ErrorResponse(exception.Message, exception.Code));
            }
        }
    }
}
