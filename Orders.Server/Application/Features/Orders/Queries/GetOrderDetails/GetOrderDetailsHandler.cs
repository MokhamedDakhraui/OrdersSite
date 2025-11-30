using Orders.Server.Application.Cqrs.Queries;
using Orders.Server.Domain;
using Orders.Server.Infrastructure.Services.Orders;

namespace Orders.Server.Application.Features.Orders.Queries.GetOrderDetails;

public class GetOrderDetailsHandler(IOrdersRepository ordersRepository) : IQueryHandler<GetOrderDetailsQuery, GetOrderDetailsResult?>
{
    public async Task<GetOrderDetailsResult?> HandleAsync(GetOrderDetailsQuery query, CancellationToken token = default)
    {
        Order? order = await ordersRepository.GetAsync(query.Id, token);
        if (order == null)
        {
            return null;
        }

        return new GetOrderDetailsResult(
            order.Id,
            order.Content,
            order.Files.ToDictionary(file => file.Id, file => file.Name),
            order.CreatedAt);
    }
}
