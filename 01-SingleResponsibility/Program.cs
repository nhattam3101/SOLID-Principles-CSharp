using System.Globalization;

namespace _01_SingleResponsibility;

internal static class Program
{
    private static void Main()
    {
        IReadOnlyDictionary<int, Product> catalog = new Dictionary<int, Product>
        {
            [1] = new("Chuột", 200_000m),
            [2] = new("Lót chuột", 100_000m),
            [3] = new("Kẹp dây", 19_999m)
        };

        var before = new Before.ShoppingCart(catalog);
        var beforeOutput = RunScenario(
            before.Items, before.TryAddItem, before.TryRemoveItem, before.CalculateTotals, before.PrintSummary);

        var after = new After.ShoppingCart(catalog);
        var pricing = new After.CartPricing();
        var printer = new After.CartSummaryPrinter();
        var afterOutput = RunScenario(
            after.Items,
            after.TryAddItem,
            after.TryRemoveItem,
            () => pricing.CalculateTotals(after.Items),
            output => printer.Print(output, after.Items, pricing.CalculateTotals(after.Items)));

        Verify(beforeOutput == afterOutput, "Before và After phải in cùng nội dung.");
        Console.WriteLine("=== Before ===");
        Console.WriteLine(beforeOutput);
        Console.WriteLine("=== After ===");
        Console.WriteLine(afterOutput);
        Console.WriteLine("Before và After đã vượt qua cùng kịch bản kiểm chứng.");
    }

    private static string RunScenario(
        IReadOnlyList<ShoppingCartItem> items,
        Func<int, int, bool> tryAddItem,
        Func<int, bool> tryRemoveItem,
        Func<(decimal Subtotal, decimal Discount, decimal Total)> calculateTotals,
        Action<TextWriter> printSummary)
    {
        using var output = new StringWriter(CultureInfo.GetCultureInfo("vi-VN"));

        Verify(tryAddItem(1, 1) && tryAddItem(1, 1), "Thêm chuột hai lần.");
        Verify(items.Count == 1 && items[0].Quantity == 2, "Cùng mã sản phẩm phải được gộp thành một dòng.");
        Verify(calculateTotals() == (400_000m, 0m, 400_000m), "Chưa đạt ngưỡng giảm giá.");

        Verify(tryAddItem(2, 1), "Thêm lót chuột.");
        Verify(calculateTotals() == (500_000m, 50_000m, 450_000m), "Giảm 10% khi vừa đạt ngưỡng.");
        printSummary(output);

        Verify(tryAddItem(3, 1), "Thêm kẹp dây để kiểm tra làm tròn.");
        Verify(calculateTotals() == (519_999m, 51_999m, 468_000m), "Làm tròn tiền giảm xuống đến đồng.");
        Verify(tryRemoveItem(3) && tryRemoveItem(2), "Xóa kẹp dây và lót chuột.");
        Verify(calculateTotals() == (400_000m, 0m, 400_000m), "Tính lại sau khi xóa sản phẩm.");

        output.WriteLine();
        Verify(!tryAddItem(1, 0), "Từ chối số lượng bằng 0.");
        output.WriteLine("Không thể thêm chuột với số lượng 0.");
        Verify(!tryAddItem(1, -1), "Từ chối số lượng âm.");
        Verify(!tryAddItem(99, 1), "Từ chối mã ngoài danh mục.");
        output.WriteLine("Không thể thêm sản phẩm có mã 99 vì mã này không có trong danh mục.");
        Verify(!tryRemoveItem(2), "Báo lỗi khi xóa mã đã vắng mặt.");
        output.WriteLine("Không thể xóa lót chuột vì sản phẩm không có trong giỏ.");
        Verify(items.Count == 1 && items[0].Quantity == 2, "Giữ nguyên giỏ sau thao tác lỗi.");

        Verify(tryRemoveItem(1) && items.Count == 0, "Xóa toàn bộ dòng kể cả khi số lượng lớn hơn một.");
        Verify(calculateTotals() == (0m, 0m, 0m), "Giỏ trống có các tổng bằng 0.");
        using var emptySummary = new StringWriter(output.FormatProvider);
        printSummary(emptySummary);
        Verify(emptySummary.ToString().Contains("Giỏ hàng trống."), "Hiển thị thông báo khi giỏ trống.");
        output.WriteLine();
        output.Write(emptySummary.ToString());

        return output.ToString();
    }

    private static void Verify(bool condition, string description)
    {
        if (!condition)
            throw new InvalidOperationException($"Kiểm chứng thất bại. {description}");
    }
}
