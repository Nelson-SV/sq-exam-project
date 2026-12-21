using FoodDelivery.Database.Models;
using FoodDelivery.Database.Repositories;
using FoodDelivery.Service.Models;

namespace FoodDelivery.Service;

public class CheckoutService(
    IMenuRepository menu,
    IOrderRepository orders,
    IDeliveryPolicy policy) : ICheckoutService
{
    public Task<IReadOnlyList<MenuItem>> GetMenuAsync() => menu.GetMenuAsync();

    public Task<Order?> GetOrderAsync(Guid id) => orders.GetAsync(id);

    public async Task<Quote> GetQuoteAsync(CheckoutRequest request)
    {
        var checkout = await CalculateAsync(request);
        return checkout.Quote;
    }

    public async Task<Order> PlaceOrderAsync(CheckoutRequest request)
    {
        var (items, quote) = await CalculateAsync(request);
        var order = new Order
        {
            Id = Guid.NewGuid(),
            DistanceKm = request.DistanceKm,
            DeliveryType = request.DeliveryType.ToString(),
            Items = items.OrderBy(item => item.ItemId).ToList(),
            Subtotal = quote.Subtotal,
            BaseFee = quote.BaseFee,
            ExpressSurcharge = quote.ExpressSurcharge
        };

        await orders.SaveAsync(order);
        return order;
    }

    private async Task<(List<OrderLine> Items, Quote Quote)> CalculateAsync(CheckoutRequest request)
    {
        if (request.Items is null or { Count: 0 })
            throw new CheckoutException("empty_basket", "Choose at least one dish.");

        var dishes = (await menu.GetMenuAsync()).ToDictionary(dish => dish.Id);
        var items = new List<OrderLine>();

        foreach (var item in request.Items)
        {
            if (item is null || !dishes.TryGetValue(item.ItemId, out var dish))
                throw new CheckoutException("unknown_item", "Choose an item from the menu.");

            if (items.Any(line => line.ItemId == item.ItemId))
                throw new CheckoutException("duplicate_item", "Use one line per dish.");

            if (item.Quantity is < 1 or > 10)
                throw new CheckoutException("invalid_quantity", "Choose 1–10 units per dish.");

            items.Add(new OrderLine
            {
                ItemId = dish.Id,
                Name = dish.Name,
                UnitPrice = dish.Price,
                Quantity = item.Quantity
            });
        }

        int subtotal = items.Sum(line => line.UnitPrice * line.Quantity);
        return (items, policy.Calculate(subtotal, request.DistanceKm, request.DeliveryType));
    }
}
