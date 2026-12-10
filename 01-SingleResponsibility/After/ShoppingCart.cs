namespace _01_SingleResponsibility.After;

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
}
