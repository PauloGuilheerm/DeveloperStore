using DeveloperStore.Application.Users.Dtos;
using MediatR;

namespace DeveloperStore.Application.Users.Commands;

public record UpdateUserCommand(int Id, UserDto User) : IRequest<UserDto?>;


