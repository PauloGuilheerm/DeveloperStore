using DeveloperStore.Application.Users.Dtos;
using DeveloperStore.Domain.Common;
using MediatR;

namespace DeveloperStore.Application.Users.Queries;

public record GetUsersQuery(
    int Page,
    int Size,
    string? Order,
    IDictionary<string, string?> Filters) : IRequest<PagedResult<UserDto>>;


