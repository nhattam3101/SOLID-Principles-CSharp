namespace _01_SingleResponsibility;

public sealed record ShoppingCartItem(int ProductId, string Title, decimal Price, int Quantity)
{
    public decimal LineTotal => Quantity * Price;
}
