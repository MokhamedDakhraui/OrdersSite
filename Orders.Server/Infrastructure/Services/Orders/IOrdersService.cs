namespace Orders.Server.Infrastructure.Services.Orders;

public interface IOrdersService
{
    Task<Guid> CreateOrderAsync(CreateOrderRequest request, CancellationToken token = default);

    Task<PagedResult<OrderSummaryDto>> ListOrdersAsync(OrdersListRequest request, CancellationToken token = default);

    Task<OrderDetailsResult?> GetOrderDetailsAsync(OrderDetailsRequest request, CancellationToken token = default);
}
