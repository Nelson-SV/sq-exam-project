namespace FoodDelivery.Database.Models;

public class MenuItem
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public int Price { get; set; }
}
