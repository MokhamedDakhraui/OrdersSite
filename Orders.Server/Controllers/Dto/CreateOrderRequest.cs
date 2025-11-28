using System.Text.Json;

namespace Orders.Server.Controllers.Dto;

public class CreateOrderRequest
{
    public required JsonDocument Content { get; set; }

    public IReadOnlyCollection<Guid> Files { get; set; } = [];
}
