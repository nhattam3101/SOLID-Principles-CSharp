namespace _05_DependencyInversion;

internal sealed class Order
{
    public Order(string customerName, decimal total)
    {
        if (string.IsNullOrWhiteSpace(customerName))
            throw new ArgumentException("Tên khách hàng bắt buộc phải có.", nameof(customerName));
        if (total <= 0m)
            throw new ArgumentOutOfRangeException(nameof(total));

        Id = Guid.NewGuid();
        CustomerName = customerName.Trim();
        Total = total;
    }

    public Guid Id { get; }
    public string CustomerName { get; }
    public decimal Total { get; }
}
