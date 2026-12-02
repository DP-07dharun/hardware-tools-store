namespace HardwareToolsStore.API.Models;

public class Order
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }

    // Set by an administrator when the order has been delivered; null = not delivered yet.
    public DateTime? DeliveredAt { get; set; }

    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }

    public List<OrderItem> Items { get; set; } = new();
}
