namespace FoodDelivery.Service.Models;

public record CheckoutRequest
{
    public required int DistanceKm { get; init; }
    public required DeliveryType DeliveryType { get; init; }
    public required List<BasketItem?> Items { get; init; }
}
