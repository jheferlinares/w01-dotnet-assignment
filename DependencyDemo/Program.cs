using Newtonsoft.Json;

Console.WriteLine("Dependency demo: use Newtonsoft.Json from NuGet.");

var order = new Order
{
    OrderId = 101,
    Customer = "Taylor",
    Items = new[]
    {
        new OrderItem("Margherita", 2, 8.99m),
        new OrderItem("Pepperoni", 1, 10.49m)
    }
};

string json = JsonConvert.SerializeObject(order, Formatting.Indented);
Console.WriteLine("Serialized order to JSON:");
Console.WriteLine(json);

Order? deserializedOrder = JsonConvert.DeserializeObject<Order>(json);
if (deserializedOrder is not null)
{
    Console.WriteLine();
    Console.WriteLine($"Order {deserializedOrder.OrderId} for {deserializedOrder.Customer} includes {deserializedOrder.Items.Length} items.");
    Console.WriteLine($"First item: {deserializedOrder.Items[0].Name} x{deserializedOrder.Items[0].Quantity}");
}

public record Order
{
    public int OrderId { get; init; }
    public string Customer { get; init; } = default!;
    public OrderItem[] Items { get; init; } = Array.Empty<OrderItem>();
}

public record OrderItem(string Name, int Quantity, decimal UnitPrice);
