using Microsoft.AspNetCore.Mvc;

namespace Orders.Server.Infrastructure.Services.Orders;

public class OrdersListRequest
{
    public int Page { get; init; }
    public int PageSize { get; init; }

    public OrdersListRequest(int page, int pageSize)
    {
        Page = page;
        PageSize = pageSize;
    }
}
