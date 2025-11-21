namespace Orders.Server.Infrastructure.Services.Orders;

public record PagedResult<T>(
    int Offset,
    int Total,
    IReadOnlyCollection<T> Items);
