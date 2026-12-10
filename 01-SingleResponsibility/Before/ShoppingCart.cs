namespace _01_SingleResponsibility.Before;

public sealed class ShoppingCart
{
    private readonly IReadOnlyDictionary<int, Product> _catalog;
    private readonly List<ShoppingCartItem> _items = new List<ShoppingCartItem>();

    public ShoppingCart(IReadOnlyDictionary<int, Product> catalog)
    {
        _catalog = catalog;
        Items = _items.AsReadOnly();
    }

    public IReadOnlyList<ShoppingCartItem> Items { get; }

    public bool TryAddItem(int productId, int quantity)
    {
        if (quantity <= 0 || !_catalog.TryGetValue(productId, out Product? product))
            return false;

        int index = FindItemIndex(productId);
        if (index == -1)
        {
            _items.Add(new ShoppingCartItem(productId, product.Title, product.Price, quantity));
            return true;
        }

        ShoppingCartItem item = _items[index];
        if (quantity > int.MaxValue - item.Quantity)
            return false;

        _items[index] = new ShoppingCartItem(item.ProductId, item.Title, item.Price, item.Quantity + quantity);
        return true;
    }

    public bool TryRemoveItem(int productId)
    {
        int index = FindItemIndex(productId);
        if (index == -1)
            return false;

        _items.RemoveAt(index);
        return true;
    }

    private int FindItemIndex(int productId)
    {
        for (int index = 0; index < _items.Count; index++)
        {
            if (_items[index].ProductId == productId)
                return index;
        }

        return -1;
    }

    public CartTotals CalculateTotals()
    {
        decimal subtotal = 0m;
        foreach (ShoppingCartItem item in _items)
            subtotal += item.LineTotal;

        decimal discount = 0m;
        if (subtotal >= 500_000m)
            discount = decimal.Floor(subtotal * 0.10m);

        return new CartTotals(subtotal, discount);
    }

    public void PrintSummary(TextWriter output)
    {
        if (_items.Count == 0)
            output.WriteLine("Giỏ hàng trống.");

        foreach (ShoppingCartItem item in _items)
        {
            output.WriteLine(
                "{0} | SL {1} | Đơn giá {2:N0} VND | Thành tiền {3:N0} VND",
                item.Title, item.Quantity, item.Price, item.LineTotal);
        }

        CartTotals totals = CalculateTotals();
        output.WriteLine("Tạm tính: {0:N0} VND", totals.Subtotal);
        output.WriteLine("Giảm giá: {0:N0} VND", totals.Discount);
        output.WriteLine("Phải trả: {0:N0} VND", totals.Total);
    }
}
