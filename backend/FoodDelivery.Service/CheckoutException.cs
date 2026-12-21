namespace FoodDelivery.Service;

public class CheckoutException(string code, string message) : Exception(message)
{
    public string Code { get; } = code;
}
