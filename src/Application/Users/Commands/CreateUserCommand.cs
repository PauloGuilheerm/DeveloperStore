using DeveloperStore.Application.Users.Dtos;
using MediatR;

namespace DeveloperStore.Application.Users.Commands;

public record CreateUserCommand(UserDto User) : IRequest<UserDto>;


