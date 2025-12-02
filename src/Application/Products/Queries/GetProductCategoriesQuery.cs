using MediatR;

namespace DeveloperStore.Application.Products.Queries;

public record GetProductCategoriesQuery : IRequest<IReadOnlyCollection<string>>;


