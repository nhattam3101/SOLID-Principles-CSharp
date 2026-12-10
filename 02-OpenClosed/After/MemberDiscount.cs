namespace _02_OpenClosed.After;

public sealed class MemberDiscount : IDiscountPolicy
{
    public decimal CalculateDiscount(decimal subtotal) => decimal.Floor(subtotal * 0.10m);
}
