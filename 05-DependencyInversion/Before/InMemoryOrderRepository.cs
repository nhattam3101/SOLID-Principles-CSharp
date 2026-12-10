namespace _05_DependencyInversion.Before;

internal sealed class InMemoryOrderRepository
{
    private readonly Dictionary<Guid, Order> _orders = [];

    public void Add(Order order) => _orders.Add(order.Id, order);

    public Order? FindById(Guid orderId) => _orders.GetValueOrDefault(orderId);
}
