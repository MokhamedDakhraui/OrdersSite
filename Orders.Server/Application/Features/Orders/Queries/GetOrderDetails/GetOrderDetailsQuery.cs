using Orders.Server.Application.Cqrs.Queries;

namespace Orders.Server.Application.Features.Orders.Queries.GetOrderDetails;

public record GetOrderDetailsQuery(Guid Id) : IQuery<GetOrderDetailsResult?>;
