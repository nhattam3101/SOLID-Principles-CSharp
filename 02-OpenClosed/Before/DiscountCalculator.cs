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
        if (subtotal < 0m)
            throw new ArgumentOutOfRangeException(nameof(subtotal));

        decimal discount;
        switch (discountType)
        {
            case DiscountType.Standard:
                discount = 0m;
                break;
            case DiscountType.Member:
                discount = decimal.Floor(subtotal * 0.10m);
                break;
            case DiscountType.Voucher:
                discount = 0m;
                if (subtotal >= 200_000m)
                    discount = 20_000m;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(discountType));
        }

        return subtotal - discount;
    }
}
