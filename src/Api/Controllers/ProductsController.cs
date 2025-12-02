using DeveloperStore.Api.Common;
using DeveloperStore.Application.Products.Commands;
using DeveloperStore.Application.Products.Dtos;
using DeveloperStore.Application.Products.Queries;
using DeveloperStore.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DeveloperStore.Api.Controllers;

[ApiController]
[Route("products")]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResponse<ProductDto>>> GetProducts(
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

        var request = new GetProductsQuery(
            page ?? 1,
            size ?? 10,
            order,
            queryParams);

        var result = await _mediator.Send(request, cancellationToken);

        return this.Paginated(result, dto => dto);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetProductByIdQuery(id), cancellationToken);

        if (result is null)
        {
            return NotFound(new ErrorResponse(
                "ResourceNotFound",
                "Product not found",
                $"The product with ID {id} does not exist"));
        }

        return result;
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<ProductDto>> Create(ProductDto dto, CancellationToken cancellationToken)
    {
        var created = await _mediator.Send(new CreateProductCommand(dto), cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize]
    public async Task<ActionResult<ProductDto>> Update(int id, ProductDto dto, CancellationToken cancellationToken)
    {
        var updated = await _mediator.Send(new UpdateProductCommand(id, dto), cancellationToken);

        if (updated is null)
        {
            return NotFound(new ErrorResponse(
                "ResourceNotFound",
                "Product not found",
                $"The product with ID {id} does not exist"));
        }

        return updated;
    }

    [HttpDelete("{id:int}")]
    [Authorize]
    public async Task<ActionResult<object>> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _mediator.Send(new DeleteProductCommand(id), cancellationToken);

        if (!deleted)
        {
            return NotFound(new ErrorResponse(
                "ResourceNotFound",
                "Product not found",
                $"The product with ID {id} does not exist"));
        }

        return new { message = "Product deleted successfully" };
    }

    [HttpGet("categories")]
    public async Task<ActionResult<IReadOnlyCollection<string>>> GetCategories(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetProductCategoriesQuery(), cancellationToken);
        return Ok(result);
    }

    [HttpGet("category/{category}")]
    public async Task<ActionResult<PagedResponse<ProductDto>>> GetByCategory(
        string category,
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

        var request = new GetProductsByCategoryQuery(
            category,
            page ?? 1,
            size ?? 10,
            order,
            queryParams);

        var result = await _mediator.Send(request, cancellationToken);

        return this.Paginated(result, dto => dto);
    }
}


