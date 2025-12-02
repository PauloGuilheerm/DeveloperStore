namespace DeveloperStore.Application.Sales.Commands;

using AutoMapper;
using DeveloperStore.Application.Sales.Dtos;
using DeveloperStore.Domain.Events;
using DeveloperStore.Domain.Repositories;
using MediatR;

public class UpdateSaleCommandHandler : IRequestHandler<UpdateSaleCommand, SaleDto?>
{
    private readonly ISaleRepository _repository;
    private readonly IMapper _mapper;
    private readonly IEventPublisher _eventPublisher;

    public UpdateSaleCommandHandler(ISaleRepository repository, IMapper mapper, IEventPublisher eventPublisher)
    {
        _repository = repository;
        _mapper = mapper;
        _eventPublisher = eventPublisher;
    }

    public async Task<SaleDto?> Handle(UpdateSaleCommand request, CancellationToken cancellationToken)
    {
        var existing = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (existing is null)
        {
            return null;
        }

        var s = request.Sale;

        existing.SetSaleNumber(s.SaleNumber);
        existing.SetDate(s.Date);
        existing.SetCustomer(s.CustomerId, s.CustomerName);
        existing.SetBranch(s.BranchId, s.BranchName);

        // Simplificação: recria os itens com base no DTO
        foreach (var item in existing.Items.ToList())
        {
            existing.RemoveItem(item.ProductId);
        }

        foreach (var item in s.Items)
        {
            existing.AddItem(item.ProductId, item.ProductName, item.UnitPrice, item.Quantity);
        }

        existing.RecalculateTotal();

        await _repository.UpdateAsync(existing, cancellationToken);

        await PublishDomainEventsAsync(existing, cancellationToken);

        return _mapper.Map<SaleDto>(existing);
    }

    private async Task PublishDomainEventsAsync(Domain.Entities.Sale sale, CancellationToken cancellationToken)
    {
        await _eventPublisher.PublishAsync(sale.DomainEvents);
        sale.ClearDomainEvents();
    }
}



