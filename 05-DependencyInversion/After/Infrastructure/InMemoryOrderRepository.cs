namespace _05_DependencyInversion.After.Infrastructure;

internal sealed class InMemoryOrderRepository : IOrderRepository
{
    private readonly Dictionary<Guid, Order> _orders = new Dictionary<Guid, Order>();

    public void Add(Order order)
    {
        _orders.Add(order.Id, order);
    }

    public Order? FindById(Guid orderId)
    {
        _orders.TryGetValue(orderId, out Order? order);
        return order;
    }
}
