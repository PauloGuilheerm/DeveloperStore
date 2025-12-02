using DeveloperStore.Application.Users.Dtos;
using MediatR;

namespace DeveloperStore.Application.Users.Queries;

public record GetUserByIdQuery(int Id) : IRequest<UserDto?>;


