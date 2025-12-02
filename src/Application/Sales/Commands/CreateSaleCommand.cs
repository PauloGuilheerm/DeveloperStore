namespace DeveloperStore.Application.Sales.Commands;

using DeveloperStore.Application.Sales.Dtos;
using MediatR;

public record CreateSaleCommand(SaleDto Sale) : IRequest<SaleDto>;



