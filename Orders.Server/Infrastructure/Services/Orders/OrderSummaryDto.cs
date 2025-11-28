using System.Text.Json;

namespace Orders.Server.Infrastructure.Services.Orders;

public record OrderSummaryDto(Guid Id, JsonDocument Content, DateTime CreatedAt);
