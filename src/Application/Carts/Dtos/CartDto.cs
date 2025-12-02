namespace DeveloperStore.Application.Carts.Dtos;

public class CartItemDto
{
    public int ProductId { get; init; }
    public int Quantity { get; init; }
}

public class CartDto
{
    public int Id { get; init; }
    public int UserId { get; init; }
    public DateTime Date { get; init; }
    public ICollection<CartItemDto> Products { get; init; } = new List<CartItemDto>();
}


