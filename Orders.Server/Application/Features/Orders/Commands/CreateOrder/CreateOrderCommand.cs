using Orders.Server.Application.Cqrs.Commands;
using System.Text.Json;

namespace Orders.Server.Application.Features.Orders.Commands.CreateOrder;

public record CreateOrderCommand(JsonDocument Content, IReadOnlyCollection<Guid> Files): ICommand<Guid>;
