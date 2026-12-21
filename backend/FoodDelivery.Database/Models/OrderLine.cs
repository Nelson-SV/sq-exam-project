using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Database.Models;

[PrimaryKey(nameof(OrderId), nameof(ItemId))]
public class OrderLine
{
    public Guid OrderId { get; set; }
    public int ItemId { get; set; }
    public required string Name { get; set; }
    public int UnitPrice { get; set; }
    public int Quantity { get; set; }
}
