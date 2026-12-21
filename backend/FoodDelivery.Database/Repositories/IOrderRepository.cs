using FoodDelivery.Database.Models;

namespace FoodDelivery.Database.Repositories;

public interface IOrderRepository
{
    Task SaveAsync(Order order);
    Task<Order?> GetAsync(Guid id);
}
