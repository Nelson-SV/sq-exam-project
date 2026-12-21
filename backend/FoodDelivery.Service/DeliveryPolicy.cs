using FoodDelivery.Service.Models;

namespace FoodDelivery.Service;

public class DeliveryPolicy : IDeliveryPolicy
{
    public Quote Calculate(int subtotal, int distanceKm, DeliveryType deliveryType)
    {
        if (subtotal < 50)
            throw new CheckoutException("minimum_order", "The minimum order is 50 DKK.");

        if (distanceKm is < 1 or > 10)
            throw new CheckoutException("invalid_distance", "Delivery distance must be 1–10 km.");

        if (deliveryType is not (DeliveryType.Standard or DeliveryType.Express))
            throw new CheckoutException("invalid_delivery_type", "Choose standard or express delivery.");

        if (deliveryType == DeliveryType.Express && distanceKm > 5)
            throw new CheckoutException("express_unavailable", "Express delivery is limited to 5 km.");

        int baseFee = distanceKm <= 5 ? 20 : 35;
        int surcharge = deliveryType == DeliveryType.Express ? 15 : 0;
        return new Quote(subtotal, subtotal >= 150 ? 0 : baseFee, surcharge);
    }
}
