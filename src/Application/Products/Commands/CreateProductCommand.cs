using DeveloperStore.Application.Products.Dtos;
using MediatR;

namespace DeveloperStore.Application.Products.Commands;

public record CreateProductCommand(ProductDto Product) : IRequest<ProductDto>;


