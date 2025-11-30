using System.Text.Json;

namespace Orders.Server.Application.Features.Orders.Queries.ListOrders;

public record OrderSummaryDto(Guid Id, JsonDocument Content, DateTime CreatedAt);
