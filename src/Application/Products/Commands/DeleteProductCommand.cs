using MediatR;

namespace DeveloperStore.Application.Products.Commands;

public record DeleteProductCommand(int Id) : IRequest<bool>;


