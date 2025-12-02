namespace DeveloperStore.Application.Products.Queries;

using DeveloperStore.Application.Products.Dtos;
using MediatR;

public record GetProductByIdQuery(int Id) : IRequest<ProductDto?>;


