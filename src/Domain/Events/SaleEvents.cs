namespace DeveloperStore.Domain.Events;

using DeveloperStore.Domain.Entities;

public interface IDomainEvent
{
    DateTime OccurredOn { get; }
}

public abstract class SaleEventBase : IDomainEvent
{
    protected SaleEventBase(Sale sale)
    {
        SaleId = sale.Id;
        SaleNumber = sale.SaleNumber;
        OccurredOn = DateTime.UtcNow;
    }

    public int SaleId { get; }
    public string SaleNumber { get; }
    public DateTime OccurredOn { get; }
}

public sealed class SaleCreatedEvent : SaleEventBase
{
    public SaleCreatedEvent(Sale sale) : base(sale)
    {
    }
}

public sealed class SaleModifiedEvent : SaleEventBase
{
    public SaleModifiedEvent(Sale sale) : base(sale)
    {
    }
}

public sealed class SaleCancelledEvent : SaleEventBase
{
    public SaleCancelledEvent(Sale sale) : base(sale)
    {
    }
}

public sealed class ItemCancelledEvent : SaleEventBase
{
    public ItemCancelledEvent(Sale sale, int productId) : base(sale)
    {
        ProductId = productId;
    }

    public int ProductId { get; }
}

public sealed class SaleDeletedEvent : IDomainEvent
{
    public SaleDeletedEvent(int saleId, string saleNumber)
    {
        SaleId = saleId;
        SaleNumber = saleNumber;
        OccurredOn = DateTime.UtcNow;
    }

    public int SaleId { get; }
    public string SaleNumber { get; }
    public DateTime OccurredOn { get; }
}



