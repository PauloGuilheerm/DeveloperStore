namespace DeveloperStore.Application.Products.Queries;

using DeveloperStore.Application.Common.Pagination;
using DeveloperStore.Application.Products.Dtos;
using DeveloperStore.Domain.Common;
using MediatR;

public record GetProductsQuery(
    int Page,
    int Size,
    string? Order,
    IDictionary<string, string?> Filters) : IRequest<PagedResult<ProductDto>>;


