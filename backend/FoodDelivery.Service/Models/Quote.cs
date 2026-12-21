namespace FoodDelivery.Service.Models;

public record Quote(int Subtotal, int BaseFee, int ExpressSurcharge)
{
    public int Total => Subtotal + BaseFee + ExpressSurcharge;
}
