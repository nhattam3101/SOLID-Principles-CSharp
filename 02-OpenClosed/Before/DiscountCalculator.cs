namespace _02_OpenClosed.Before;

public enum DiscountType
{
    Standard,
    Member,
    Voucher
}

public sealed class DiscountCalculator
{
    public decimal CalculatePayable(decimal subtotal, DiscountType discountType)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(subtotal);

        var discount = discountType switch
        {
            DiscountType.Standard => 0m,
            DiscountType.Member => decimal.Floor(subtotal * 0.10m),
            DiscountType.Voucher => subtotal >= 200_000m ? 20_000m : 0m,
            _ => throw new ArgumentOutOfRangeException(nameof(discountType))
        };

        return subtotal - discount;
    }
}
