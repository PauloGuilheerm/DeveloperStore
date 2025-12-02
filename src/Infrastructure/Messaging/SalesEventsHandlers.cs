namespace DeveloperStore.Infrastructure.Messaging;

using DeveloperStore.Domain.Events;
using DeveloperStore.Domain.Repositories;
using DeveloperStore.Infrastructure.Persistence.Mongo;
using DeveloperStore.Infrastructure.Repositories;
using Microsoft.Extensions.Logging;
using Rebus.Handlers;

internal static class SalesReadModelMapper
{
    public static SalesReadModel FromSale(Domain.Entities.Sale sale)
    {
        return new SalesReadModel
        {
            SaleId = sale.Id,
            SaleNumber = sale.SaleNumber,
            CustomerName = sale.CustomerName,
            BranchName = sale.BranchName,
            TotalAmount = sale.TotalAmount,
            IsCancelled = sale.IsCancelled,
            Date = sale.Date,
            Items = sale.Items.Select(i => new SalesReadItemModel
            {
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                UnitPrice = i.UnitPrice,
                Quantity = i.Quantity,
                DiscountPercentage = i.DiscountPercentage,
                LineTotal = i.LineTotal
            }).ToList()
        };
    }
}

public class SaleCreatedEventHandler : IHandleMessages<SaleCreatedEvent>, IDomainEventHandler<SaleCreatedEvent>
{
    private readonly ILogger<SaleCreatedEventHandler> _logger;
    private readonly ISaleRepository _sales;
    private readonly ISalesReadRepository _readRepository;

    public SaleCreatedEventHandler(
        ILogger<SaleCreatedEventHandler> logger,
        ISaleRepository sales,
        ISalesReadRepository readRepository)
    {
        _logger = logger;
        _sales = sales;
        _readRepository = readRepository;
    }

    public async Task HandleAsync(SaleCreatedEvent domainEvent)
    {
        await Handle(domainEvent);
    }

    public async Task Handle(SaleCreatedEvent message)
    {
        try
        {
            _logger.LogInformation("SaleCreatedEvent received for Sale {SaleId} ({SaleNumber})", message.SaleId, message.SaleNumber);

            Domain.Entities.Sale? sale = null;
            if (message.SaleId > 0)
            {
                sale = await _sales.GetByIdAsync(message.SaleId);
            }
            
            // Se SaleId for 0 (ainda não foi atribuído), buscar pelo SaleNumber
            if (sale is null && !string.IsNullOrEmpty(message.SaleNumber))
            {
                // Buscar a venda mais recente com esse SaleNumber
                var allSales = await _sales.GetPagedAsync(1, 100, "date desc", new Dictionary<string, string?>());
                sale = allSales.Data.FirstOrDefault(s => s.SaleNumber == message.SaleNumber);
            }
            
            if (sale is null)
            {
                _logger.LogWarning("Sale {SaleId} ({SaleNumber}) not found when processing SaleCreatedEvent", message.SaleId, message.SaleNumber);
                return;
            }

            var model = SalesReadModelMapper.FromSale(sale);
            await _readRepository.UpsertAsync(model);
            
            _logger.LogInformation("Sale {SaleId} successfully projected to read model", message.SaleId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, 
                "Error processing SaleCreatedEvent for Sale {SaleId} ({SaleNumber}). Exception: {ExceptionMessage}", 
                message.SaleId, message.SaleNumber, ex.Message);
            // Não re-lançar para não quebrar o processamento do bus
        }
    }
}

public class SaleModifiedEventHandler : IHandleMessages<SaleModifiedEvent>, IDomainEventHandler<SaleModifiedEvent>
{
    private readonly ILogger<SaleModifiedEventHandler> _logger;
    private readonly ISaleRepository _sales;
    private readonly ISalesReadRepository _readRepository;

    public SaleModifiedEventHandler(
        ILogger<SaleModifiedEventHandler> logger,
        ISaleRepository sales,
        ISalesReadRepository readRepository)
    {
        _logger = logger;
        _sales = sales;
        _readRepository = readRepository;
    }

    public async Task HandleAsync(SaleModifiedEvent domainEvent)
    {
        await Handle(domainEvent);
    }

    public async Task Handle(SaleModifiedEvent message)
    {
        try
        {
            _logger.LogInformation("SaleModifiedEvent received for Sale {SaleId} ({SaleNumber})", message.SaleId, message.SaleNumber);

            Domain.Entities.Sale? sale = null;
            if (message.SaleId > 0)
            {
                sale = await _sales.GetByIdAsync(message.SaleId);
            }
            
            // Se SaleId for 0 (ainda não foi atribuído), buscar pelo SaleNumber
            if (sale is null && !string.IsNullOrEmpty(message.SaleNumber))
            {
                var allSales = await _sales.GetPagedAsync(1, 100, "date desc", new Dictionary<string, string?>());
                sale = allSales.Data.FirstOrDefault(s => s.SaleNumber == message.SaleNumber);
            }
            
            if (sale is null)
            {
                _logger.LogWarning("Sale {SaleId} ({SaleNumber}) not found when processing SaleModifiedEvent", message.SaleId, message.SaleNumber);
                return;
            }

            var model = SalesReadModelMapper.FromSale(sale);
            await _readRepository.UpsertAsync(model);
            
            _logger.LogInformation("Sale {SaleId} read model successfully updated", message.SaleId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, 
                "Error processing SaleModifiedEvent for Sale {SaleId} ({SaleNumber}). Exception: {ExceptionMessage}", 
                message.SaleId, message.SaleNumber, ex.Message);
        }
    }
}

public class SaleCancelledEventHandler : IHandleMessages<SaleCancelledEvent>, IDomainEventHandler<SaleCancelledEvent>
{
    private readonly ILogger<SaleCancelledEventHandler> _logger;
    private readonly ISaleRepository _sales;
    private readonly ISalesReadRepository _readRepository;

    public SaleCancelledEventHandler(
        ILogger<SaleCancelledEventHandler> logger,
        ISaleRepository sales,
        ISalesReadRepository readRepository)
    {
        _logger = logger;
        _sales = sales;
        _readRepository = readRepository;
    }

    public async Task HandleAsync(SaleCancelledEvent domainEvent)
    {
        await Handle(domainEvent);
    }

    public async Task Handle(SaleCancelledEvent message)
    {
        try
        {
            _logger.LogInformation("SaleCancelledEvent received for Sale {SaleId} ({SaleNumber})", message.SaleId, message.SaleNumber);

            var sale = await _sales.GetByIdAsync(message.SaleId);
            if (sale is null)
            {
                _logger.LogWarning("Sale {SaleId} not found when processing SaleCancelledEvent", message.SaleId);
                return;
            }

            var model = SalesReadModelMapper.FromSale(sale);
            await _readRepository.UpsertAsync(model);
            
            _logger.LogInformation("Sale {SaleId} read model updated with cancelled status", message.SaleId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, 
                "Error processing SaleCancelledEvent for Sale {SaleId} ({SaleNumber}). Exception: {ExceptionMessage}", 
                message.SaleId, message.SaleNumber, ex.Message);
        }
    }
}

public class ItemCancelledEventHandler : IHandleMessages<ItemCancelledEvent>, IDomainEventHandler<ItemCancelledEvent>
{
    private readonly ILogger<ItemCancelledEventHandler> _logger;
    private readonly ISaleRepository _sales;
    private readonly ISalesReadRepository _readRepository;

    public ItemCancelledEventHandler(
        ILogger<ItemCancelledEventHandler> logger,
        ISaleRepository sales,
        ISalesReadRepository readRepository)
    {
        _logger = logger;
        _sales = sales;
        _readRepository = readRepository;
    }

    public async Task HandleAsync(ItemCancelledEvent domainEvent)
    {
        await Handle(domainEvent);
    }

    public async Task Handle(ItemCancelledEvent message)
    {
        try
        {
            _logger.LogInformation(
                "ItemCancelledEvent received for Sale {SaleId} ({SaleNumber}) Product {ProductId}",
                message.SaleId,
                message.SaleNumber,
                message.ProductId);

            var sale = await _sales.GetByIdAsync(message.SaleId);
            if (sale is null)
            {
                _logger.LogWarning("Sale {SaleId} not found when processing ItemCancelledEvent", message.SaleId);
                return;
            }

            var model = SalesReadModelMapper.FromSale(sale);
            await _readRepository.UpsertAsync(model);
            
            _logger.LogInformation("Sale {SaleId} read model updated after item cancellation", message.SaleId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, 
                "Error processing ItemCancelledEvent for Sale {SaleId} ({SaleNumber}) Product {ProductId}. Exception: {ExceptionMessage}", 
                message.SaleId, message.SaleNumber, message.ProductId, ex.Message);
        }
    }
}

public class SaleDeletedEventHandler : IHandleMessages<SaleDeletedEvent>, IDomainEventHandler<SaleDeletedEvent>
{
    private readonly ILogger<SaleDeletedEventHandler> _logger;
    private readonly ISalesReadRepository _readRepository;

    public SaleDeletedEventHandler(
        ILogger<SaleDeletedEventHandler> logger,
        ISalesReadRepository readRepository)
    {
        _logger = logger;
        _readRepository = readRepository;
    }

    public async Task HandleAsync(SaleDeletedEvent domainEvent)
    {
        await Handle(domainEvent);
    }

    public async Task Handle(SaleDeletedEvent message)
    {
        try
        {
            _logger.LogInformation("SaleDeletedEvent received for Sale {SaleId} ({SaleNumber})", message.SaleId, message.SaleNumber);

            await _readRepository.DeleteAsync(message.SaleId);
            
            _logger.LogInformation("Sale {SaleId} read model successfully deleted", message.SaleId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, 
                "Error processing SaleDeletedEvent for Sale {SaleId} ({SaleNumber}). Exception: {ExceptionMessage}", 
                message.SaleId, message.SaleNumber, ex.Message);
        }
    }
}



