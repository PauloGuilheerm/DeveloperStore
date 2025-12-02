namespace DeveloperStore.Application.Sales.Commands;

using AutoMapper;
using DeveloperStore.Application.Sales.Dtos;
using DeveloperStore.Domain.Events;
using DeveloperStore.Domain.Repositories;
using MediatR;

public class CancelSaleCommandHandler : IRequestHandler<CancelSaleCommand, SaleDto?>
{
    private readonly ISaleRepository _repository;
    private readonly IMapper _mapper;
    private readonly IEventPublisher _eventPublisher;

    public CancelSaleCommandHandler(ISaleRepository repository, IMapper mapper, IEventPublisher eventPublisher)
    {
        _repository = repository;
        _mapper = mapper;
        _eventPublisher = eventPublisher;
    }

    public async Task<SaleDto?> Handle(CancelSaleCommand request, CancellationToken cancellationToken)
    {
        var sale = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (sale is null)
        {
            return null;
        }

        sale.CancelSale();

        await _repository.UpdateAsync(sale, cancellationToken);

        await PublishDomainEventsAsync(sale, cancellationToken);

        return _mapper.Map<SaleDto>(sale);
    }

    private async Task PublishDomainEventsAsync(Domain.Entities.Sale sale, CancellationToken cancellationToken)
    {
        await _eventPublisher.PublishAsync(sale.DomainEvents);
        sale.ClearDomainEvents();
    }
}



