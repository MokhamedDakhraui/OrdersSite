using Orders.Server.Application.Cqrs.Queries;
using Orders.Server.Domain;
using Orders.Server.Infrastructure.Services.Orders;

namespace Orders.Server.Application.Features.Orders.Queries.ListOrders;

public class ListOrdersHandler(IOrdersRepository ordersRepository) : IQueryHandler<ListOrdersQuery, PagedResult<OrderSummaryDto>>
{
    public Task<PagedResult<OrderSummaryDto>> HandleAsync(ListOrdersQuery command, CancellationToken token = default)
    {
        int offset = (command.Page - 1) * command.PageSize;

        return ordersRepository.ListAsync(
            order => order.CreatedAt,
            OrderSorting.Descending,
            order => new OrderSummaryDto(order.Id, order.Content, order.CreatedAt),
            offset,
            command.PageSize,
            token);
    }
}
