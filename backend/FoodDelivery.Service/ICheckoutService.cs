using FoodDelivery.Database.Models;
using FoodDelivery.Service.Models;

namespace FoodDelivery.Service;

public interface ICheckoutService
{
    Task<IReadOnlyList<MenuItem>> GetMenuAsync();
    Task<Quote> GetQuoteAsync(CheckoutRequest request);
    Task<Order> PlaceOrderAsync(CheckoutRequest request);
    Task<Order?> GetOrderAsync(Guid id);
}
