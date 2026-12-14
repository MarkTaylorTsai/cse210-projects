namespace Cse210.Final.Foundation2;

internal static class Program
{
    private static void Main()
    {
        var domestic = new Order(new Customer("Emily Johnson", new Address("742 Evergreen Terrace", "Rexburg", "ID", "USA")));
        domestic.AddProduct(new Product("Notebook", "NB-101", 3.50m, 4));
        domestic.AddProduct(new Product("Gel Pens (10 pack)", "GP-220", 8.99m, 1));
        domestic.AddProduct(new Product("Backpack", "BP-330", 39.95m, 1));

        var international = new Order(new Customer("Wei Lin", new Address("100 Xinyi Road", "Taipei", "Taipei City", "Taiwan")));
        international.AddProduct(new Product("Wireless Mouse", "WM-440", 24.00m, 1));
        international.AddProduct(new Product("USB-C Hub", "UH-550", 32.50m, 2));

        int number = 1;
        foreach (Order order in new[] { domestic, international })
        {
            Console.WriteLine($"=== Order {number++} ===");
            Console.WriteLine("Packing label:");
            Console.WriteLine(order.GetPackingLabel());
            Console.WriteLine();
            Console.WriteLine("Shipping label:");
            Console.WriteLine(order.GetShippingLabel());
            Console.WriteLine();
            Console.WriteLine($"Shipping: ${order.GetShippingCost():0.00}");
            Console.WriteLine($"Total price: ${order.GetTotalPrice():0.00}");
            Console.WriteLine();
        }
    }
}
