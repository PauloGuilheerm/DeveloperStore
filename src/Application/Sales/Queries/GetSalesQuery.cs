namespace DeveloperStore.Application.Sales.Queries;

using DeveloperStore.Application.Sales.Dtos;
using DeveloperStore.Domain.Common;
using MediatR;

public record GetSalesQuery(
    int Page,
    int Size,
    string? OrderBy,
    IDictionary<string, string?> Filters) : IRequest<PagedResult<SaleDto>>;



