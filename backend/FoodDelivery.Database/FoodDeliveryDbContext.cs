using FoodDelivery.Database.Models;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Database;

public class FoodDeliveryDbContext(DbContextOptions<FoodDeliveryDbContext> options) : DbContext(options)
{
    public DbSet<MenuItem> Menu => Set<MenuItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderLine> OrderLines => Set<OrderLine>();
}
