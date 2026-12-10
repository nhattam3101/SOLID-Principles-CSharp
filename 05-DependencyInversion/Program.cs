namespace _05_DependencyInversion;

internal static class Program
{
    private static void Main()
    {
        var before = new Before.OrderService();
        VerifyOrderFlow("Before", before.PlaceOrder, before.FindOrder);

        var repository = new After.Infrastructure.InMemoryOrderRepository();
        var after = new After.OrderService(repository);
        VerifyOrderFlow("After", after.PlaceOrder, after.FindOrder);

        var unavailableService = new After.OrderService(new UnavailableOrderRepository());
        VerifyThrows<IOException>(() => unavailableService.PlaceOrder("An", 250_000m));
        Console.WriteLine("After — Thay repository để mô phỏng lỗi lưu. Service báo lỗi cho caller.");
    }

    private static void VerifyOrderFlow(
        string version,
        Func<string, decimal, Order> placeOrder,
        Func<Guid, Order?> findOrder)
    {
        VerifyThrows<ArgumentException>(() => placeOrder("   ", 250_000m));
        VerifyThrows<ArgumentOutOfRangeException>(() => placeOrder("An", 0m));

        var first = placeOrder("  An  ", 250_000m);
        var second = placeOrder("Bình", 500_000m);
        Verify(first.Id != Guid.Empty && first.Id != second.Id, "Mỗi đơn phải có ID riêng.");
        Verify(findOrder(first.Id) is { CustomerName: "An", Total: 250_000m },
            "Phải đọc lại được đơn đầu tiên với tên đã chuẩn hóa.");
        Verify(findOrder(second.Id) is { CustomerName: "Bình", Total: 500_000m },
            "Lưu đơn mới phải giữ được cả hai đơn.");
        Verify(findOrder(Guid.Empty) is null, "ID chưa tồn tại phải trả về null.");

        Console.WriteLine($"{version} — Đã tạo và đọc lại đơn hàng, từ chối dữ liệu không hợp lệ.");
    }

    private static void VerifyThrows<TException>(Action action) where TException : Exception
    {
        try
        {
            action();
        }
        catch (TException)
        {
            return;
        }

        throw new InvalidOperationException($"Mong đợi ngoại lệ {typeof(TException).Name}.");
    }

    private static void Verify(bool condition, string description)
    {
        if (!condition)
            throw new InvalidOperationException(description);
    }

    private sealed class UnavailableOrderRepository : After.IOrderRepository
    {
        public void Add(Order order) => throw new IOException("Kho lưu trữ tạm thời không khả dụng.");

        public Order? FindById(Guid orderId) => throw new IOException("Kho lưu trữ tạm thời không khả dụng.");
    }
}
