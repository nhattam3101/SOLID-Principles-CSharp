namespace _05_DependencyInversion.After;

internal interface IOrderRepository
{
    void Add(Order order);
    Order? FindById(Guid orderId);
}
