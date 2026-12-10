namespace _02_OpenClosed.After;

public sealed class DiscountCalculator
{
    public decimal CalculatePayable(decimal subtotal, IDiscountPolicy policy)
    {
        if (subtotal < 0m)
            throw new ArgumentOutOfRangeException(nameof(subtotal));

        decimal discount = policy.CalculateDiscount(subtotal);
        if (discount < 0m || discount > subtotal)
            throw new InvalidOperationException("Tiền giảm phải nằm trong khoảng từ 0 đến tạm tính.");

        return subtotal - discount;
    }
}
