using Orders.Server.Domain;
using System.Linq.Expressions;

namespace Orders.Server.Infrastructure.Services.Orders;

public enum OrderSorting
{
    Descending,
    Ascending,
}

public interface IOrdersRepository
{
    void Add(Order order);

    Task<Order?> GetAsync(Guid id, CancellationToken token = default);

    Task<PagedResult<TResult>> ListAsync<TOrderProperty, TResult>(
        Expression<Func<Order, TOrderProperty>> orderBy,
        OrderSorting orderDirection,
        Expression<Func<Order, TResult>> selector,
        int offset = 0,
        int? limit = null,
        CancellationToken token = default);

    Task SaveChangesAsync(CancellationToken token = default);
}
