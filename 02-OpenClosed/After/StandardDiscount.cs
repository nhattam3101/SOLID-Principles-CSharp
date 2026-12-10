namespace _02_OpenClosed.After;

public sealed class StandardDiscount : IDiscountPolicy
{
    public decimal CalculateDiscount(decimal subtotal)
    {
        return 0m;
    }
}
