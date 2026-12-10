namespace _02_OpenClosed.After;

public sealed class VoucherDiscount : IDiscountPolicy
{
    public decimal CalculateDiscount(decimal subtotal) => subtotal >= 200_000m ? 20_000m : 0m;
}
