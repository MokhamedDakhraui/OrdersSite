using System.Text.Json;

namespace Orders.Server.Application.Features.Orders.Queries.GetOrderDetails;

public record GetOrderDetailsResult(Guid Id, JsonDocument Content, Dictionary<Guid, string> Files, DateTime CreatedAt);
