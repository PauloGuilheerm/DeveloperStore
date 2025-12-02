using DeveloperStore.Application.Products.Dtos;
using MediatR;

namespace DeveloperStore.Application.Products.Commands;

public record UpdateProductCommand(int Id, ProductDto Product) : IRequest<ProductDto?>;


