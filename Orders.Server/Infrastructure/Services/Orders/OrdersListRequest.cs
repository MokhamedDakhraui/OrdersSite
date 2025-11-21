using System.ComponentModel.DataAnnotations;

namespace Orders.Server.Infrastructure.Services.Orders;

public class OrdersListRequest(int page, int pageSize)
{
    [Range(1, int.MaxValue)]
    public int Page { get; init; } = page;

    [Range(1, 200)]
    public int PageSize { get; init; } = pageSize;
}
