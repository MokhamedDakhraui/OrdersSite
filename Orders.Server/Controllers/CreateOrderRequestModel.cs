using System.Text.Json;

namespace Orders.Server.Controllers;

public class CreateOrderRequestModel
{
    public required JsonDocument Content { get; set; }

    public IReadOnlyCollection<Guid> Files { get; set; } = [];
}
