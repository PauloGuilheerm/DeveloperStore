using DeveloperStore.Application.Carts.Dtos;
using DeveloperStore.Domain.Common;
using MediatR;

namespace DeveloperStore.Application.Carts.Queries;

public record GetCartsQuery(
    int Page,
    int Size,
    string? Order,
    IDictionary<string, string?> Filters) : IRequest<PagedResult<CartDto>>;


