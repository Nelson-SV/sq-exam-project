using FoodDelivery.Database.Models;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Database.Repositories;

public class MenuRepository(FoodDeliveryDbContext db) : IMenuRepository
{
    public async Task<IReadOnlyList<MenuItem>> GetMenuAsync()
    {
        return await db.Menu.AsNoTracking().OrderBy(item => item.Id).ToListAsync();
    }
}
