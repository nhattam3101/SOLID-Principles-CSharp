namespace _05_DependencyInversion.After;

internal sealed class OrderService(IOrderRepository repository)
{
    public Order PlaceOrder(string customerName, decimal total)
    {
        var order = new Order(customerName, total);
        repository.Add(order);
        return order;
    }

    public Order? FindOrder(Guid orderId) => repository.FindById(orderId);
}
