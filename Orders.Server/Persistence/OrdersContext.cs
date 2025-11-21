using Microsoft.EntityFrameworkCore;
using Orders.Server.Domain;

namespace Orders.Server.Persistence;

public class OrdersContext(DbContextOptions<OrdersContext> options) : DbContext(options)
{
    public required DbSet<Order> Orders { get; set; }

    public required DbSet<OrderFile> Files { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(OrdersContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
