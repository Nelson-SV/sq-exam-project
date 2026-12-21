using FoodDelivery.Database.Models;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Database.Repositories;

public class OrderRepository(FoodDeliveryDbContext db) : IOrderRepository
{
    public async Task SaveAsync(Order order)
    {
        db.Orders.Add(order);
        await db.SaveChangesAsync();
    }

    public Task<Order?> GetAsync(Guid id)
    {
        return db.Orders.AsNoTracking()
            .Include(order => order.Items.OrderBy(item => item.ItemId))
            .SingleOrDefaultAsync(order => order.Id == id);
    }
}
