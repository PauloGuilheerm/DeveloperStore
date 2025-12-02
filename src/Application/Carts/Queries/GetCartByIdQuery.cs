using DeveloperStore.Application.Carts.Dtos;
using MediatR;

namespace DeveloperStore.Application.Carts.Queries;

public record GetCartByIdQuery(int Id) : IRequest<CartDto?>;


