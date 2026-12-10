namespace _01_SingleResponsibility.After;

public sealed class CartPricing
{
    public CartTotals CalculateTotals(IReadOnlyList<ShoppingCartItem> items)
    {
        decimal subtotal = 0m;
        foreach (ShoppingCartItem item in items)
            subtotal += item.LineTotal;

        decimal discount = 0m;
        if (subtotal >= 500_000m)
            discount = decimal.Floor(subtotal * 0.10m);

        return new CartTotals(subtotal, discount);
    }
}
