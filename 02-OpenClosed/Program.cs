using System.Globalization;
using _02_OpenClosed.After;
using _02_OpenClosed.Before;

namespace _02_OpenClosed;

internal static class Program
{
    private static void Main()
    {
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("vi-VN");
        var before = new Before.DiscountCalculator();
        var after = new After.DiscountCalculator();

        var standard = new StandardDiscount();
        var member = new MemberDiscount();
        var voucher = new VoucherDiscount();

        ShowResult("Khách thường", 250_000m,
            before.CalculatePayable(250_000m, DiscountType.Standard),
            after.CalculatePayable(250_000m, standard));

        ShowResult("Thành viên với tiền giảm cần làm tròn", 225_009m,
            before.CalculatePayable(250_009m, DiscountType.Member),
            after.CalculatePayable(250_009m, member));

        ShowResult("Voucher dưới ngưỡng", 199_999m,
            before.CalculatePayable(199_999m, DiscountType.Voucher),
            after.CalculatePayable(199_999m, voucher));

        ShowResult("Voucher đúng ngưỡng", 180_000m,
            before.CalculatePayable(200_000m, DiscountType.Voucher),
            after.CalculatePayable(200_000m, voucher));

        ShowResult("Voucher trên ngưỡng", 230_000m,
            before.CalculatePayable(250_000m, DiscountType.Voucher),
            after.CalculatePayable(250_000m, voucher));

        ShowResult("Đơn rỗng", 0m,
            before.CalculatePayable(0m, DiscountType.Member),
            after.CalculatePayable(0m, member));
    }

    private static void ShowResult(string label, decimal expected, decimal before, decimal after)
    {
        if (before != expected || after != expected)
            throw new InvalidOperationException($"Sai số tiền phải trả trong trường hợp {label}.");

        Console.WriteLine($"{label} — Before và After cùng trả {expected:N0} VND.");
    }
}
