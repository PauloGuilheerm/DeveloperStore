using DeveloperStore.Api.Common;
using DeveloperStore.Application.Sales.Commands;
using DeveloperStore.Application.Sales.Dtos;
using DeveloperStore.Application.Sales.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DeveloperStore.Api.Controllers;

[ApiController]
[Route("sales")]
public class SalesController : ControllerBase
{
    private readonly IMediator _mediator;

    public SalesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResponse<SaleDto>>> GetSales(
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

        var request = new GetSalesQuery(
            page ?? 1,
            size ?? 10,
            order,
            queryParams);

        var result = await _mediator.Send(request, cancellationToken);

        return this.Paginated(result, dto => dto);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<SaleDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetSaleByIdQuery(id), cancellationToken);

        if (result is null)
        {
            return NotFound(new ErrorResponse(
                "ResourceNotFound",
                "Sale not found",
                $"The sale with ID {id} does not exist"));
        }

        return result;
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<SaleDto>> Create(SaleDto dto, CancellationToken cancellationToken)
    {
        var created = await _mediator.Send(new CreateSaleCommand(dto), cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize]
    public async Task<ActionResult<SaleDto>> Update(int id, SaleDto dto, CancellationToken cancellationToken)
    {
        var updated = await _mediator.Send(new UpdateSaleCommand(id, dto), cancellationToken);

        if (updated is null)
        {
            return NotFound(new ErrorResponse(
                "ResourceNotFound",
                "Sale not found",
                $"The sale with ID {id} does not exist"));
        }

        return updated;
    }

    [HttpDelete("{id:int}")]
    [Authorize]
    public async Task<ActionResult<object>> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _mediator.Send(new DeleteSaleCommand(id), cancellationToken);

        if (!deleted)
        {
            return NotFound(new ErrorResponse(
                "ResourceNotFound",
                "Sale not found",
                $"The sale with ID {id} does not exist"));
        }

        return new { message = "Sale deleted successfully" };
    }

    [HttpPatch("{id:int}/cancel")]
    [Authorize]
    public async Task<ActionResult<SaleDto>> Cancel(int id, CancellationToken cancellationToken)
    {
        var cancelled = await _mediator.Send(new CancelSaleCommand(id), cancellationToken);

        if (cancelled is null)
        {
            return NotFound(new ErrorResponse(
                "ResourceNotFound",
                "Sale not found",
                $"The sale with ID {id} does not exist"));
        }

        return cancelled;
    }
}



