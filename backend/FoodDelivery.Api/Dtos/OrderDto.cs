using FoodDelivery.Database.Models;
using FoodDelivery.Service.Models;

namespace FoodDelivery.Api.Dtos;

public record OrderLineDto(int ItemId, string Name, int UnitPrice, int Quantity);

public record OrderDto(
    Guid Id,
    int DistanceKm,
    DeliveryType DeliveryType,
    List<OrderLineDto> Items,
    QuoteDto Quote)
{
    public OrderDto(Order order) : this(
        order.Id,
        order.DistanceKm,
        Enum.Parse<DeliveryType>(order.DeliveryType),
        order.Items.Select(item =>
            new OrderLineDto(item.ItemId, item.Name, item.UnitPrice, item.Quantity)).ToList(),
        new QuoteDto(new Quote(order.Subtotal, order.BaseFee, order.ExpressSurcharge)))
    {
    }
}
