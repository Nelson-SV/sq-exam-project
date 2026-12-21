using FoodDelivery.Service.Models;

namespace FoodDelivery.Service;

public interface IDeliveryPolicy
{
    Quote Calculate(int subtotal, int distanceKm, DeliveryType deliveryType);
}
