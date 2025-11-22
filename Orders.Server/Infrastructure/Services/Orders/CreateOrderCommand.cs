using System.Text.Json;

namespace Orders.Server.Infrastructure.Services.Orders;

public record CreateOrderCommand(JsonDocument Content, IReadOnlyCollection<Guid> Files);
