using Orders.Server.Application.Cqrs.Queries;
using Orders.Server.Domain;

namespace Orders.Server.Application.Features.Orders.Queries.ListOrders;

public record ListOrdersQuery(int Page, int PageSize): IQuery<PagedResult<OrderSummaryDto>>;