namespace Orders.Server.Infrastructure.Services.Orders;

public interface IOrdersService
{
    Task<Guid> CreateOrderAsync(CreateOrderCommand command, CancellationToken token = default);

    Task<PagedResult<OrderSummaryDto>> ListOrdersAsync(OrdersListCommand command, CancellationToken token = default);

    Task<OrderDetailsResult?> GetOrderDetailsAsync(OrderDetailsCommand command, CancellationToken token = default);
}
