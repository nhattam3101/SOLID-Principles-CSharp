namespace _01_SingleResponsibility;

public sealed class CartTotals
{
    public CartTotals(decimal subtotal, decimal discount)
    {
        Subtotal = subtotal;
        Discount = discount;
        Total = subtotal - discount;
    }

    public decimal Subtotal { get; }
    public decimal Discount { get; }
    public decimal Total { get; }
}
