namespace Orders.Server.Infrastructure.Services.Orders;

public record CreateOrderRequest(string Content, IReadOnlyCollection<Guid> Files);
