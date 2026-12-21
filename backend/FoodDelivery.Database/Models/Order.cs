namespace FoodDelivery.Database.Models;

public class Order
{
    public Guid Id { get; set; }
    public int DistanceKm { get; set; }
    public required string DeliveryType { get; set; }
    public int Subtotal { get; set; }
    public int BaseFee { get; set; }
    public int ExpressSurcharge { get; set; }
    public List<OrderLine> Items { get; set; } = [];
}
