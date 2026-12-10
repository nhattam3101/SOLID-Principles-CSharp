namespace _05_DependencyInversion;

internal static class Program
{
    private static void Main()
    {
        RunBefore();
        RunAfter();
        ShowStorageFailure();
    }

    private static void RunBefore()
    {
        var service = new Before.OrderService();

        Order first = service.PlaceOrder("  An  ", 250_000m);
        Order second = service.PlaceOrder("Bình", 500_000m);
        Verify(first.Id != Guid.Empty && first.Id != second.Id, "Mỗi đơn phải có ID riêng.");
        VerifyOrder(service.FindOrder(first.Id), "An", 250_000m);
        VerifyOrder(service.FindOrder(second.Id), "Bình", 500_000m);
        Verify(service.FindOrder(Guid.Empty) == null, "ID chưa tồn tại phải trả về null.");

        Console.WriteLine("Before — Đã tạo và đọc lại hai đơn hàng.");
    }

    private static void RunAfter()
    {
        var repository = new After.Infrastructure.InMemoryOrderRepository();
        var service = new After.OrderService(repository);

        Order first = service.PlaceOrder("  An  ", 250_000m);
        Order second = service.PlaceOrder("Bình", 500_000m);
        Verify(first.Id != Guid.Empty && first.Id != second.Id, "Mỗi đơn phải có ID riêng.");
        VerifyOrder(service.FindOrder(first.Id), "An", 250_000m);
        VerifyOrder(service.FindOrder(second.Id), "Bình", 500_000m);
        Verify(service.FindOrder(Guid.Empty) == null, "ID chưa tồn tại phải trả về null.");

        Console.WriteLine("After — Đã tạo và đọc lại hai đơn hàng.");
    }

    private static void ShowStorageFailure()
    {
        var service = new After.OrderService(new UnavailableOrderRepository());
        try
        {
            service.PlaceOrder("An", 250_000m);
        }
        catch (IOException)
        {
            Console.WriteLine("After — Repository báo lỗi lưu và service chuyển lỗi cho bên gọi.");
            return;
        }

        throw new InvalidOperationException("Mong đợi lỗi khi lưu đơn hàng.");
    }

    private static void VerifyOrder(Order? order, string customerName, decimal total)
    {
        Verify(order != null && order.CustomerName == customerName && order.Total == total,
            "Đơn hàng đọc lại phải đúng với thông tin đã lưu.");
    }

    private static void Verify(bool condition, string description)
    {
        if (!condition)
            throw new InvalidOperationException(description);
    }

    private sealed class UnavailableOrderRepository : After.IOrderRepository
    {
        public void Add(Order order)
        {
            throw new IOException("Kho lưu trữ tạm thời không khả dụng.");
        }

        public Order? FindById(Guid orderId)
        {
            throw new IOException("Kho lưu trữ tạm thời không khả dụng.");
        }
    }
}
