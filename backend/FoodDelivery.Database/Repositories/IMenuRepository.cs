using FoodDelivery.Database.Models;

namespace FoodDelivery.Database.Repositories;

public interface IMenuRepository
{
    Task<IReadOnlyList<MenuItem>> GetMenuAsync();
}
