namespace DeveloperStore.Application.Sales.Commands;

using DeveloperStore.Application.Sales.Dtos;
using MediatR;

public record UpdateSaleCommand(int Id, SaleDto Sale) : IRequest<SaleDto?>;



