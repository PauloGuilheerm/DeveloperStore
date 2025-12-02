namespace DeveloperStore.Domain.Entities;

using DeveloperStore.Domain.Enums;
using DeveloperStore.Domain.Events;

public class Sale
{
    private readonly List<SaleItem> _items = new();
    private readonly List<IDomainEvent> _domainEvents = new();

    public int Id { get; private set; }
    public string SaleNumber { get; private set; } = string.Empty;
    public DateTime Date { get; private set; }
    public int CustomerId { get; private set; }
    public string CustomerName { get; private set; } = string.Empty;
    public int BranchId { get; private set; }
    public string BranchName { get; private set; } = string.Empty;
    public IReadOnlyCollection<SaleItem> Items => _items.AsReadOnly();
    public decimal TotalAmount { get; private set; }
    public SaleStatus Status { get; private set; } = SaleStatus.Active;
    public bool IsCancelled => Status == SaleStatus.Cancelled;

    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    private Sale()
    {
    }

    private Sale(
        string saleNumber,
        DateTime date,
        int customerId,
        string customerName,
        int branchId,
        string branchName)
    {
        SetSaleNumber(saleNumber);
        SetDate(date);
        SetCustomer(customerId, customerName);
        SetBranch(branchId, branchName);
        Status = SaleStatus.Active;
        TotalAmount = 0m;
        AddEvent(new SaleCreatedEvent(this));
    }

    public static Sale Create(
        string saleNumber,
        DateTime date,
        int customerId,
        string customerName,
        int branchId,
        string branchName)
    {
        return new Sale(saleNumber, date, customerId, customerName, branchId, branchName);
    }

    public void SetSaleNumber(string saleNumber)
    {
        SaleNumber = string.IsNullOrWhiteSpace(saleNumber)
            ? throw new ArgumentException(nameof(saleNumber))
            : saleNumber;
    }

    public void SetDate(DateTime date)
    {
        Date = date;
    }

    public void SetCustomer(int customerId, string customerName)
    {
        if (customerId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(customerId));
        }

        if (string.IsNullOrWhiteSpace(customerName))
        {
            throw new ArgumentException(nameof(customerName));
        }

        CustomerId = customerId;
        CustomerName = customerName;
    }

    public void SetBranch(int branchId, string branchName)
    {
        if (branchId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(branchId));
        }

        if (string.IsNullOrWhiteSpace(branchName))
        {
            throw new ArgumentException(nameof(branchName));
        }

        BranchId = branchId;
        BranchName = branchName;
    }

    public SaleItem AddItem(
        int productId,
        string productName,
        decimal unitPrice,
        int quantity)
    {
        EnsureNotCancelled();

        var item = new SaleItem(productId, productName, unitPrice, quantity);
        _items.Add(item);
        RecalculateTotal();
        AddEvent(new SaleModifiedEvent(this));
        return item;
    }

    public void RemoveItem(int productId)
    {
        EnsureNotCancelled();

        var existing = _items.FirstOrDefault(i => i.ProductId == productId);
        if (existing is null)
        {
            return;
        }

        _items.Remove(existing);
        RecalculateTotal();
        AddEvent(new ItemCancelledEvent(this, productId));
        AddEvent(new SaleModifiedEvent(this));
    }

    public void UpdateItemQuantity(int productId, int quantity)
    {
        EnsureNotCancelled();

        var existing = _items.FirstOrDefault(i => i.ProductId == productId)
            ?? throw new KeyNotFoundException($"Item with product id {productId} not found in sale.");

        existing.SetQuantity(quantity);
        RecalculateTotal();
        AddEvent(new SaleModifiedEvent(this));
    }

    public void CancelSale()
    {
        if (IsCancelled)
        {
            // Cancelamento não pode ser revertido e não faz sentido repetir
            return;
        }

        Status = SaleStatus.Cancelled;
        AddEvent(new SaleCancelledEvent(this));
    }

    public void RecalculateTotal()
    {
        TotalAmount = _items.Sum(i => i.LineTotal);
    }

    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }

    private void EnsureNotCancelled()
    {
        if (IsCancelled)
        {
            throw new InvalidOperationException("Cancelled sales cannot be modified.");
        }
    }

    private void AddEvent(IDomainEvent @event)
    {
        _domainEvents.Add(@event);
    }
}



