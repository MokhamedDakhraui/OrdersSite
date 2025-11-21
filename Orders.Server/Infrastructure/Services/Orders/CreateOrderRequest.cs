using System.Text.Json;

namespace Orders.Server.Infrastructure.Services.Orders;

public class CreateOrderRequest
{
    public required JsonDocument Content { get; set; }

    public required IReadOnlyCollection<Guid> Files { get; set; }
}
