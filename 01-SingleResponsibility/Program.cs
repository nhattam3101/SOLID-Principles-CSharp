using System.Globalization;

namespace _01_SingleResponsibility;

internal static class Program
{
    private static void Main()
    {
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("vi-VN");
        var catalog = new Dictionary<int, Product>
        {
            { 1, new Product("Chuột", 200_000m) },
            { 2, new Product("Lót chuột", 100_000m) },
            { 3, new Product("Kẹp dây", 19_999m) }
        };

        Console.WriteLine("=== Before ===");
        RunBefore(catalog);
        Console.WriteLine();
        Console.WriteLine("=== After ===");
        RunAfter(catalog);
        Console.WriteLine();
        Console.WriteLine("Before và After đã vượt qua cùng kịch bản kiểm chứng.");
    }

    private static void RunBefore(Dictionary<int, Product> catalog)
    {
        var cart = new Before.ShoppingCart(catalog);

        Verify(cart.TryAddItem(1, 1), "Thêm chuột lần đầu.");
        Verify(cart.TryAddItem(1, 1), "Thêm chuột lần hai.");
        Verify(cart.Items.Count == 1 && cart.Items[0].Quantity == 2, "Gộp cùng mã sản phẩm.");
        VerifyTotals(cart.CalculateTotals(), 400_000m, 0m, 400_000m);

        Verify(cart.TryAddItem(2, 1), "Thêm lót chuột.");
        VerifyTotals(cart.CalculateTotals(), 500_000m, 50_000m, 450_000m);
        cart.PrintSummary(Console.Out);

        Verify(cart.TryAddItem(3, 1), "Thêm kẹp dây để kiểm tra làm tròn.");
        VerifyTotals(cart.CalculateTotals(), 519_999m, 51_999m, 468_000m);
        Verify(cart.TryRemoveItem(3), "Xóa kẹp dây.");
        Verify(cart.TryRemoveItem(2), "Xóa lót chuột.");
        VerifyTotals(cart.CalculateTotals(), 400_000m, 0m, 400_000m);

        Console.WriteLine();
        Verify(!cart.TryAddItem(1, 0), "Từ chối số lượng bằng 0.");
        Console.WriteLine("Không thể thêm chuột với số lượng 0.");
        Verify(!cart.TryAddItem(1, -1), "Từ chối số lượng âm.");
        Verify(!cart.TryAddItem(99, 1), "Từ chối mã ngoài danh mục.");
        Console.WriteLine("Không thể thêm sản phẩm có mã 99 vì mã này không có trong danh mục.");
        Verify(!cart.TryRemoveItem(2), "Từ chối xóa mã chưa có trong giỏ.");
        Console.WriteLine("Không thể xóa lót chuột vì sản phẩm không có trong giỏ.");
        Verify(cart.Items.Count == 1 && cart.Items[0].Quantity == 2, "Giữ nguyên giỏ sau thao tác lỗi.");

        Verify(cart.TryRemoveItem(1) && cart.Items.Count == 0, "Xóa toàn bộ dòng chuột.");
        VerifyTotals(cart.CalculateTotals(), 0m, 0m, 0m);
        Console.WriteLine();
        cart.PrintSummary(Console.Out);
    }

    private static void RunAfter(Dictionary<int, Product> catalog)
    {
        var cart = new After.ShoppingCart(catalog);
        var pricing = new After.CartPricing();
        var printer = new After.CartSummaryPrinter();

        Verify(cart.TryAddItem(1, 1), "Thêm chuột lần đầu.");
        Verify(cart.TryAddItem(1, 1), "Thêm chuột lần hai.");
        Verify(cart.Items.Count == 1 && cart.Items[0].Quantity == 2, "Gộp cùng mã sản phẩm.");
        VerifyTotals(pricing.CalculateTotals(cart.Items), 400_000m, 0m, 400_000m);

        Verify(cart.TryAddItem(2, 1), "Thêm lót chuột.");
        VerifyTotals(pricing.CalculateTotals(cart.Items), 500_000m, 50_000m, 450_000m);
        printer.Print(Console.Out, cart.Items, pricing.CalculateTotals(cart.Items));

        Verify(cart.TryAddItem(3, 1), "Thêm kẹp dây để kiểm tra làm tròn.");
        VerifyTotals(pricing.CalculateTotals(cart.Items), 519_999m, 51_999m, 468_000m);
        Verify(cart.TryRemoveItem(3), "Xóa kẹp dây.");
        Verify(cart.TryRemoveItem(2), "Xóa lót chuột.");
        VerifyTotals(pricing.CalculateTotals(cart.Items), 400_000m, 0m, 400_000m);

        Console.WriteLine();
        Verify(!cart.TryAddItem(1, 0), "Từ chối số lượng bằng 0.");
        Console.WriteLine("Không thể thêm chuột với số lượng 0.");
        Verify(!cart.TryAddItem(1, -1), "Từ chối số lượng âm.");
        Verify(!cart.TryAddItem(99, 1), "Từ chối mã ngoài danh mục.");
        Console.WriteLine("Không thể thêm sản phẩm có mã 99 vì mã này không có trong danh mục.");
        Verify(!cart.TryRemoveItem(2), "Từ chối xóa mã chưa có trong giỏ.");
        Console.WriteLine("Không thể xóa lót chuột vì sản phẩm không có trong giỏ.");
        Verify(cart.Items.Count == 1 && cart.Items[0].Quantity == 2, "Giữ nguyên giỏ sau thao tác lỗi.");

        Verify(cart.TryRemoveItem(1) && cart.Items.Count == 0, "Xóa toàn bộ dòng chuột.");
        VerifyTotals(pricing.CalculateTotals(cart.Items), 0m, 0m, 0m);
        Console.WriteLine();
        printer.Print(Console.Out, cart.Items, pricing.CalculateTotals(cart.Items));
    }

    private static void VerifyTotals(CartTotals totals, decimal subtotal, decimal discount, decimal total)
    {
        Verify(totals.Subtotal == subtotal && totals.Discount == discount && totals.Total == total,
            "Tạm tính, tiền giảm và tiền phải trả phải đúng.");
    }

    private static void Verify(bool condition, string description)
    {
        if (!condition)
            throw new InvalidOperationException(description);
    }
}
