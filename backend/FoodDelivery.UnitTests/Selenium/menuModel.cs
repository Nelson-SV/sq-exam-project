namespace FoodDelivery.UnitTests.Selenium;

public class menuModel
{
    public int Id { get; set; }
    public int Quantity { get; set; }

    public menuModel(int Id, int Quantity)
    {
        this.Id = Id;
        this.Quantity = Quantity;
    }

}