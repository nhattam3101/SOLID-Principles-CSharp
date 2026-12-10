namespace _01_SingleResponsibility.Before;

public sealed class ShoppingCart
{
    private readonly IReadOnlyDictionary<int, Product> _catalog;
    private readonly List<ShoppingCartItem> _items = [];

    public ShoppingCart(IReadOnlyDictionary<int, Product> catalog)
    {
        _catalog = catalog;
        Items = _items.AsReadOnly();
    }

    public IReadOnlyList<ShoppingCartItem> Items { get; }

    public bool TryAddItem(int productId, int quantity)
    {
        if (quantity <= 0 || !_catalog.TryGetValue(productId, out var product))
            return false;

        var index = _items.FindIndex(item => item.ProductId == productId);
        if (index < 0)
        {
            _items.Add(new ShoppingCartItem(productId, product.Title, product.Price, quantity));
            return true;
        }

        var existing = _items[index];
        if (quantity > int.MaxValue - existing.Quantity)
            return false;

        _items[index] = existing with { Quantity = existing.Quantity + quantity };
        return true;
    }

    public bool TryRemoveItem(int productId)
    {
        var index = _items.FindIndex(item => item.ProductId == productId);
        if (index < 0)
            return false;

        _items.RemoveAt(index);
        return true;
    }

    public (decimal Subtotal, decimal Discount, decimal Total) CalculateTotals()
    {
        var subtotal = _items.Sum(item => item.LineTotal);
        var discount = subtotal >= 500_000m ? decimal.Floor(subtotal * 0.10m) : 0m;
        return (subtotal, discount, subtotal - discount);
    }

    public void PrintSummary(TextWriter output)
    {
        if (_items.Count == 0)
            output.WriteLine("Giỏ hàng trống.");

        foreach (var item in _items)
            output.WriteLine(
                "{0} | SL {1} | Đơn giá {2:N0} VND | Thành tiền {3:N0} VND",
                item.Title, item.Quantity, item.Price, item.LineTotal);

        var (subtotal, discount, total) = CalculateTotals();
        output.WriteLine("Tạm tính: {0:N0} VND", subtotal);
        output.WriteLine("Giảm giá: {0:N0} VND", discount);
        output.WriteLine("Phải trả: {0:N0} VND", total);
    }
}
