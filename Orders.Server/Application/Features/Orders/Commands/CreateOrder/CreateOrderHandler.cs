using Orders.Server.Application.Cqrs.Commands;
using Orders.Server.Domain;
using Orders.Server.Infrastructure.Exceptions;
using Orders.Server.Infrastructure.Services.Files;
using Orders.Server.Infrastructure.Services.Orders;

namespace Orders.Server.Application.Features.Orders.Commands.CreateOrder;

public class CreateOrderHandler(
    ILogger<CreateOrderHandler> logger,
    IOrdersRepository ordersRepository,
    IFileMetadataRepository fileRepository) : ICommandHandler<CreateOrderCommand, Guid>
{
    public async Task<Guid> HandleAsync(CreateOrderCommand command, CancellationToken token = default)
    {
        var fileIds = new HashSet<Guid>(command.Files);

        IReadOnlyCollection<OrderFile> files = await fileRepository.GetFilesAsync(
            file => fileIds.Contains(file.Id),
            file => file,
            token);

        if (files.Count != fileIds.Count)
        {
            var missingFileIds = fileIds.Except(files.Select(file => file.Id));
            throw new OrderFilesNotFoundException(missingFileIds);
        }

        var order = new Order(Guid.NewGuid(), DateTime.UtcNow, command.Content, files);

        ordersRepository.Add(order);

        await ordersRepository.SaveChangesAsync(token);

        logger.LogInformation("Created order {OrderId}", order.Id);

        return order.Id;
    }
}
