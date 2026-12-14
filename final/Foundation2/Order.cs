namespace Cse210.Final.Foundation2;

public class Order
{
    public const decimal DomesticShipping = 5m;
    public const decimal InternationalShipping = 35m;

    private readonly List<Product> _products = new List<Product>();
    private readonly Customer _customer;

    public Order(Customer customer)
    {
        _customer = customer;
    }

    public void AddProduct(Product product)
    {
        _products.Add(product);
    }

    public decimal GetShippingCost() => _customer.LivesInUsa() ? DomesticShipping : InternationalShipping;

    public decimal GetTotalPrice() => _products.Sum(p => p.GetTotalCost()) + GetShippingCost();

    public string GetPackingLabel() =>
        string.Join("\n", _products.Select(p => $"{p.GetName()} (ID: {p.GetProductId()})"));

    public string GetShippingLabel() => $"{_customer.GetName()}\n{_customer.GetAddress().GetFullAddress()}";
}
