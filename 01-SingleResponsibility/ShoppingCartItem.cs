namespace _01_SingleResponsibility;

public sealed class ShoppingCartItem
{
    public ShoppingCartItem(int productId, string title, decimal price, int quantity)
    {
        ProductId = productId;
        Title = title;
        Price = price;
        Quantity = quantity;
    }

    public int ProductId { get; }
    public string Title { get; }
    public decimal Price { get; }
    public int Quantity { get; }

    public decimal LineTotal
    {
        get { return Price * Quantity; }
    }
}
