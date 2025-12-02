using DeveloperStore.Api.Common;
using DeveloperStore.Application.Carts.Commands;
using DeveloperStore.Application.Carts.Dtos;
using DeveloperStore.Application.Carts.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DeveloperStore.Api.Controllers;

[ApiController]
[Route("carts")]
public class CartsController : ControllerBase
{
    private readonly IMediator _mediator;

    public CartsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResponse<CartDto>>> GetCarts(
        [FromQuery(Name = "_page")] int? page,
        [FromQuery(Name = "_size")] int? size,
        [FromQuery(Name = "_order")] string? order,
        CancellationToken cancellationToken)
    {
        var queryParams = HttpContext.Request.Query
            .Where(kvp => !string.Equals(kvp.Key, "_page", StringComparison.OrdinalIgnoreCase)
                          && !string.Equals(kvp.Key, "_size", StringComparison.OrdinalIgnoreCase)
                          && !string.Equals(kvp.Key, "_order", StringComparison.OrdinalIgnoreCase))
            .ToDictionary(kvp => kvp.Key, kvp => (string?)kvp.Value.ToString());

        var request = new GetCartsQuery(
            page ?? 1,
            size ?? 10,
            order,
            queryParams);

        var result = await _mediator.Send(request, cancellationToken);

        return this.Paginated(result, dto => dto);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CartDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetCartByIdQuery(id), cancellationToken);

        if (result is null)
        {
            return NotFound(new ErrorResponse(
                "ResourceNotFound",
                "Cart not found",
                $"The cart with ID {id} does not exist"));
        }

        return result;
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<CartDto>> Create(CartDto dto, CancellationToken cancellationToken)
    {
        var created = await _mediator.Send(new CreateCartCommand(dto), cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize]
    public async Task<ActionResult<CartDto>> Update(int id, CartDto dto, CancellationToken cancellationToken)
    {
        var updated = await _mediator.Send(new UpdateCartCommand(id, dto), cancellationToken);

        if (updated is null)
        {
            return NotFound(new ErrorResponse(
                "ResourceNotFound",
                "Cart not found",
                $"The cart with ID {id} does not exist"));
        }

        return updated;
    }

    [HttpDelete("{id:int}")]
    [Authorize]
    public async Task<ActionResult<object>> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _mediator.Send(new DeleteCartCommand(id), cancellationToken);

        if (!deleted)
        {
            return NotFound(new ErrorResponse(
                "ResourceNotFound",
                "Cart not found",
                $"The cart with ID {id} does not exist"));
        }

        return new { message = "Cart deleted successfully" };
    }
}


