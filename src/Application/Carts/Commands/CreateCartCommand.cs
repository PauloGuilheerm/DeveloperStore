using DeveloperStore.Application.Carts.Dtos;
using MediatR;

namespace DeveloperStore.Application.Carts.Commands;

public record CreateCartCommand(CartDto Cart) : IRequest<CartDto>;


