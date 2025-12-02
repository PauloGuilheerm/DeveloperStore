using DeveloperStore.Application.Products.Dtos;
using DeveloperStore.Domain.Common;
using MediatR;

namespace DeveloperStore.Application.Products.Queries;

public record GetProductsByCategoryQuery(
    string Category,
    int Page,
    int Size,
    string? Order,
    IDictionary<string, string?> Filters) : IRequest<PagedResult<ProductDto>>;


