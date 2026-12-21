using FoodDelivery.Service.Models;

namespace FoodDelivery.Api.Dtos;

public record BasketItemDto(int ItemId, int Quantity);

public record CheckoutRequestDto
{
    public required int DistanceKm { get; init; }
    public required DeliveryType DeliveryType { get; init; }
    public required List<BasketItemDto?> Items { get; init; }

    public CheckoutRequest ToRequest() => new()
    {
        DistanceKm = DistanceKm,
        DeliveryType = DeliveryType,
        Items = Items.Select(item => item is null ? null : new BasketItem(item.ItemId, item.Quantity)).ToList()
    };
}
