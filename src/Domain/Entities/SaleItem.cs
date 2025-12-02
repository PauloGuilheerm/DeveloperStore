namespace DeveloperStore.Domain.Entities;

public class SaleItem
{
    public int ProductId { get; private set; }
    public string ProductName { get; private set; } = string.Empty;
    public decimal UnitPrice { get; private set; }
    public int Quantity { get; private set; }
    public decimal DiscountPercentage { get; private set; }
    public decimal LineTotal { get; private set; }

    private SaleItem()
    {
    }

    internal SaleItem(
        int productId,
        string productName,
        decimal unitPrice,
        int quantity)
    {
        SetProduct(productId, productName, unitPrice);
        SetQuantity(quantity);
        ApplyDiscountRules();
        RecalculateLineTotal();
    }

    internal void SetProduct(int productId, string productName, decimal unitPrice)
    {
        if (productId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(productId));
        }

        if (string.IsNullOrWhiteSpace(productName))
        {
            throw new ArgumentException(nameof(productName));
        }

        if (unitPrice < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(unitPrice));
        }

        ProductId = productId;
        ProductName = productName;
        UnitPrice = unitPrice;
    }

    internal void SetQuantity(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity));
        }

        Quantity = quantity;
        ApplyDiscountRules();
        RecalculateLineTotal();
    }

    internal void ApplyDiscountRules()
    {
        if (Quantity > 20)
        {
            throw new InvalidOperationException("It is not allowed to sell more than 20 identical items.");
        }

        if (Quantity < 4)
        {
            DiscountPercentage = 0m;
        }
        else if (Quantity < 10)
        {
            DiscountPercentage = 0.10m;
        }
        else
        {
            DiscountPercentage = 0.20m;
        }
    }

    internal void RecalculateLineTotal()
    {
        var gross = UnitPrice * Quantity;
        LineTotal = gross * (1 - DiscountPercentage);
    }
}



