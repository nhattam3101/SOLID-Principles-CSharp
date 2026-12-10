namespace _05_DependencyInversion;

internal sealed class Order
{
    public Order(string customerName, decimal total)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(customerName);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(total);

        Id = Guid.NewGuid();
        CustomerName = customerName.Trim();
        Total = total;
    }

    public Guid Id { get; }
    public string CustomerName { get; }
    public decimal Total { get; }
}
