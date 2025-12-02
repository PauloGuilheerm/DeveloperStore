namespace DeveloperStore.Infrastructure.Persistence.Mongo;

public class SalesReadItemModel
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal DiscountPercentage { get; set; }
    public decimal LineTotal { get; set; }
}

public class SalesReadModel
{
    public string Id { get; set; } = string.Empty; // Mongo ObjectId as string
    public int SaleId { get; set; }
    public string SaleNumber { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string BranchName { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public bool IsCancelled { get; set; }
    public DateTime Date { get; set; }
    public List<SalesReadItemModel> Items { get; set; } = new();
}



