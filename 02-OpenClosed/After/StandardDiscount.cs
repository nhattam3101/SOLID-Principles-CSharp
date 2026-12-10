namespace _02_OpenClosed.After;

public sealed class StandardDiscount : IDiscountPolicy
{
    public decimal CalculateDiscount(decimal subtotal) => 0m;
}
