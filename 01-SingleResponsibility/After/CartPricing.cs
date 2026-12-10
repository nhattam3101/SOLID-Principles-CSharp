namespace _01_SingleResponsibility.After;

public sealed class CartPricing
{
    public (decimal Subtotal, decimal Discount, decimal Total) CalculateTotals(
        IReadOnlyList<ShoppingCartItem> items)
    {
        var subtotal = items.Sum(item => item.LineTotal);
        var discount = subtotal >= 500_000m ? decimal.Floor(subtotal * 0.10m) : 0m;
        return (subtotal, discount, subtotal - discount);
    }
}
