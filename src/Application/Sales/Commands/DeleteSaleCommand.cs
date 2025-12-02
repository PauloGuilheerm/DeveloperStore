namespace DeveloperStore.Application.Sales.Commands;

using MediatR;

public record DeleteSaleCommand(int Id) : IRequest<bool>;



