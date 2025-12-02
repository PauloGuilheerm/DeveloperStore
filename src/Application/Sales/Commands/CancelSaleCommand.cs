namespace DeveloperStore.Application.Sales.Commands;

using DeveloperStore.Application.Sales.Dtos;
using MediatR;

public record CancelSaleCommand(int Id) : IRequest<SaleDto?>;



