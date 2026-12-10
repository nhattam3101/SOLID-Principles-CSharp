namespace _05_DependencyInversion.Before;

internal sealed class OrderService
{
    private readonly InMemoryOrderRepository _repository = new();

    public Order PlaceOrder(string customerName, decimal total)
    {
        var order = new Order(customerName, total);
        _repository.Add(order);
        return order;
    }

    public Order? FindOrder(Guid orderId) => _repository.FindById(orderId);
}
