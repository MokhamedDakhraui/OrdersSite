using System.Text.Json;

namespace Orders.Server.Infrastructure.Services.Orders;

public record OrderDetailsResult(Guid Id, JsonDocument Content, Dictionary<Guid, string> Files, DateTime CreatedAt);
