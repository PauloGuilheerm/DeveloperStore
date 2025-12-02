namespace DeveloperStore.Application.Sales.Queries;

using DeveloperStore.Application.Sales.Dtos;
using MediatR;

public record GetSaleByIdQuery(int Id) : IRequest<SaleDto?>;



