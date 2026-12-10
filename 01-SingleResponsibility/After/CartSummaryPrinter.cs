namespace _01_SingleResponsibility.After;

public sealed class CartSummaryPrinter
{
    public void Print(
        TextWriter output,
        IReadOnlyList<ShoppingCartItem> items,
        (decimal Subtotal, decimal Discount, decimal Total) totals)
    {
        if (items.Count == 0)
            output.WriteLine("Giỏ hàng trống.");

        foreach (var item in items)
            output.WriteLine(
                "{0} | SL {1} | Đơn giá {2:N0} VND | Thành tiền {3:N0} VND",
                item.Title, item.Quantity, item.Price, item.LineTotal);

        output.WriteLine("Tạm tính: {0:N0} VND", totals.Subtotal);
        output.WriteLine("Giảm giá: {0:N0} VND", totals.Discount);
        output.WriteLine("Phải trả: {0:N0} VND", totals.Total);
    }
}
