namespace _05_DependencyInversion.After.Infrastructure;

internal sealed class InMemoryOrderRepository : IOrderRepository
{
    private readonly Dictionary<Guid, Order> _orders = [];

    public void Add(Order order) => _orders.Add(order.Id, order);

    public Order? FindById(Guid orderId) => _orders.GetValueOrDefault(orderId);
}
