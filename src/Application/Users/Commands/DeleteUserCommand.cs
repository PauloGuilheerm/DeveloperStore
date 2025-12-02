using MediatR;

namespace DeveloperStore.Application.Users.Commands;

public record DeleteUserCommand(int Id) : IRequest<bool>;


