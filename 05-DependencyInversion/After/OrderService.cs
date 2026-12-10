namespace _05_DependencyInversion.After;

internal sealed class OrderService
{
    private readonly IOrderRepository _repository;

    public OrderService(IOrderRepository repository)
    {
        _repository = repository;
    }

    public Order PlaceOrder(string customerName, decimal total)
    {
        var order = new Order(customerName, total);
        _repository.Add(order);
        return order;
    }

    public Order? FindOrder(Guid orderId)
    {
        return _repository.FindById(orderId);
    }
}
