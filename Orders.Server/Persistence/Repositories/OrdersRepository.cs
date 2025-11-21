using Microsoft.EntityFrameworkCore;
using Orders.Server.Domain;
using Orders.Server.Infrastructure.Services.Orders;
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

    public async Task<PagedResult<TResult>> ListAsync<TOrderProperty, TResult>(
        Expression<Func<Order, TOrderProperty>> orderBy,
        OrderSorting orderDirection,
        Expression<Func<Order, TResult>> selector,
        int offset = 0,
        int? limit = null,
        CancellationToken token = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(offset);

        var orders = context.Orders.AsNoTracking();

        int totalCount = await orders.CountAsync(token);

        IQueryable<Order> sortedOrders = (orderDirection == OrderSorting.Ascending)
            ? orders.OrderBy(orderBy)
            : orders.OrderByDescending(orderBy);

        if (offset > 0)
        {
            sortedOrders = sortedOrders.Skip(offset);
        }

        if (limit.HasValue)
        {
            sortedOrders = sortedOrders.Take(limit.Value);
        }

        TResult[] resultOrders = await sortedOrders
            .Select(selector)
            .ToArrayAsync(token);

        return new PagedResult<TResult>(
            offset,
            totalCount,
            resultOrders);
    }

    public Task SaveChangesAsync(CancellationToken token = default)
    {
        return context.SaveChangesAsync(token);
    }
}
