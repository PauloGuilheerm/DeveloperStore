namespace DeveloperStore.Application.Sales.Commands;

using AutoMapper;
using DeveloperStore.Application.Sales.Dtos;
using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Events;
using DeveloperStore.Domain.Repositories;
using MediatR;

public class CreateSaleCommandHandler : IRequestHandler<CreateSaleCommand, SaleDto>
{
    private readonly ISaleRepository _repository;
    private readonly IMapper _mapper;
    private readonly IEventPublisher _eventPublisher;

    public CreateSaleCommandHandler(ISaleRepository repository, IMapper mapper, IEventPublisher eventPublisher)
    {
        _repository = repository;
        _mapper = mapper;
        _eventPublisher = eventPublisher;
    }

    public async Task<SaleDto> Handle(CreateSaleCommand request, CancellationToken cancellationToken)
    {
        var s = request.Sale;

        var sale = Sale.Create(
            s.SaleNumber,
            s.Date,
            s.CustomerId,
            s.CustomerName,
            s.BranchId,
            s.BranchName);

        foreach (var item in s.Items)
        {
            sale.AddItem(item.ProductId, item.ProductName, item.UnitPrice, item.Quantity);
        }

        sale.RecalculateTotal();

        await _repository.AddAsync(sale, cancellationToken);

        await PublishDomainEventsAsync(sale, cancellationToken);

        return _mapper.Map<SaleDto>(sale);
    }

    private async Task PublishDomainEventsAsync(Sale sale, CancellationToken cancellationToken)
    {
        await _eventPublisher.PublishAsync(sale.DomainEvents);
        sale.ClearDomainEvents();
    }
}



