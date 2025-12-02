namespace DeveloperStore.Application.Sales.Commands;

using DeveloperStore.Domain.Events;
using DeveloperStore.Domain.Repositories;
using MediatR;

public class DeleteSaleCommandHandler : IRequestHandler<DeleteSaleCommand, bool>
{
    private readonly ISaleRepository _repository;
    private readonly IEventPublisher _eventPublisher;

    public DeleteSaleCommandHandler(ISaleRepository repository, IEventPublisher eventPublisher)
    {
        _repository = repository;
        _eventPublisher = eventPublisher;
    }

    public async Task<bool> Handle(DeleteSaleCommand request, CancellationToken cancellationToken)
    {
        var sale = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (sale is null)
        {
            return false;
        }

        var saleNumber = sale.SaleNumber;
        await _repository.DeleteAsync(sale, cancellationToken);

        // Publicar evento de deleção para sincronizar com read model
        var deletedEvent = new SaleDeletedEvent(sale.Id, saleNumber);
        await _eventPublisher.PublishAsync(new[] { deletedEvent });

        return true;
    }
}



