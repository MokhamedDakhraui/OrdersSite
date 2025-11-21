using Microsoft.EntityFrameworkCore;
using Orders.Server.Domain;
using Orders.Server.Infrastructure.Services.Orders;
using System.Linq;
using System.Linq.Expressions;

namespace Orders.Server.Persistence.Repositories;

public class OrdersRepository(OrdersContext context) : IOrdersRepository
{
    public void Add(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);

        context.Orders.Add(order);
    }

    public Task<Order?> GetAsync(Guid id, CancellationToken token = default)
    {
        return context.Orders
            .AsNoTracking()
            .Include(order => order.Files)
            .SingleOrDefaultAsync(order => order.Id == id, token);
    }

    public async Task<PagedResult<TResult>> ListAsync<TResult>(
        Expression<Func<Order, object>> orderBy,
        OrderSorting orderDirection,
        Expression<Func<Order, TResult>> selector,
        Range? range = null,
        CancellationToken token = default)
    {
        var orders = context.Orders.AsNoTracking();

        int totalCount = await orders.CountAsync(token);

        IQueryable<Order> sortedOrders = (orderDirection == OrderSorting.Ascending)
            ? orders.OrderBy(orderBy)
            : orders.OrderByDescending(orderBy);

        if (range.HasValue)
        {
            sortedOrders = sortedOrders.Take(range.Value);
        }

        TResult[] resultOrders = await sortedOrders
            .Select(selector)
            .ToArrayAsync(token);

        return new PagedResult<TResult>(
            range?.Start.Value ?? 0,
            totalCount,
            resultOrders);
    }

    public Task SaveChangesAsync(CancellationToken token = default)
    {
        return context.SaveChangesAsync(token);
    }
}
