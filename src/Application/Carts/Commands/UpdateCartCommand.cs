using DeveloperStore.Application.Carts.Dtos;
using MediatR;

namespace DeveloperStore.Application.Carts.Commands;

public record UpdateCartCommand(int Id, CartDto Cart) : IRequest<CartDto?>;


