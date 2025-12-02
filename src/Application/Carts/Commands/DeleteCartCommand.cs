using MediatR;

namespace DeveloperStore.Application.Carts.Commands;

public record DeleteCartCommand(int Id) : IRequest<bool>;


