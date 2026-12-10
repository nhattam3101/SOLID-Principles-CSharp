using System.Globalization;
using _02_OpenClosed.After;
using _02_OpenClosed.Before;

namespace _02_OpenClosed;

internal static class Program
{
    private static void Main()
    {
        var before = new Before.DiscountCalculator();
        var after = new After.DiscountCalculator();
        var culture = CultureInfo.GetCultureInfo("vi-VN");
        var standard = new StandardDiscount();
        var member = new MemberDiscount();
        var voucher = new VoucherDiscount();

        (string Label, decimal Subtotal, DiscountType Type, IDiscountPolicy Policy, decimal Expected)[] cases =
        [
            ("Khách thường", 250_000m, DiscountType.Standard, standard, 250_000m),
            ("Thành viên với tiền giảm cần làm tròn", 250_009m, DiscountType.Member, member, 225_009m),
            ("Voucher dưới ngưỡng", 199_999m, DiscountType.Voucher, voucher, 199_999m),
            ("Voucher đúng ngưỡng", 200_000m, DiscountType.Voucher, voucher, 180_000m),
            ("Voucher trên ngưỡng", 250_000m, DiscountType.Voucher, voucher, 230_000m),
            ("Đơn rỗng", 0m, DiscountType.Member, member, 0m)
        ];

        foreach (var (label, subtotal, type, policy, expected) in cases)
        {
            var beforeResult = before.CalculatePayable(subtotal, type);
            var afterResult = after.CalculatePayable(subtotal, policy);
            if (beforeResult != expected || afterResult != expected)
                throw new InvalidOperationException($"Sai số tiền phải trả trong trường hợp {label}.");

            Console.WriteLine($"{label} — Before và After cùng trả {expected.ToString("N0", culture)} VND.");
        }
    }
}
