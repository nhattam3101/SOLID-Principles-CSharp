namespace _01_SingleResponsibility;

public sealed class Product
{
    public Product(string title, decimal price)
    {
        Title = title;
        Price = price;
    }

    public string Title { get; }
    public decimal Price { get; }
}
