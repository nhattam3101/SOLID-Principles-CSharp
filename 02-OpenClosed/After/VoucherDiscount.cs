namespace _02_OpenClosed.After;

public sealed class VoucherDiscount : IDiscountPolicy
{
    public decimal CalculateDiscount(decimal subtotal)
    {
        if (subtotal >= 200_000m)
            return 20_000m;

        return 0m;
    }
}
