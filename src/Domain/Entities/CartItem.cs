namespace DeveloperStore.Domain.Entities;

public class CartItem
{
    public int ProductId { get; private set; }
    public int Quantity { get; private set; }

    private CartItem()
    {
    }

    public CartItem(int productId, int quantity)
    {
        SetProduct(productId);
        SetQuantity(quantity);
    }

    public void SetProduct(int productId)
    {
        if (productId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(productId));
        }

        ProductId = productId;
    }

    public void SetQuantity(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity));
        }

        Quantity = quantity;
    }
}


