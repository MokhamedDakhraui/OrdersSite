using Orders.Server.Domain;
using Orders.Server.Infrastructure.Exceptions;
using Orders.Server.Infrastructure.Services.Files;

namespace Orders.Server.Infrastructure.Services.Orders;

public class OrdersService(
    ILogger<OrdersService> logger,
    IOrdersRepository ordersRepository,
    IFileMetadataRepository fileRepository) : IOrdersService
{
    public async Task<Guid> CreateOrderAsync(CreateOrderCommand command, CancellationToken token = default)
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

    public Task<PagedResult<OrderSummaryDto>> ListOrdersAsync(OrdersListCommand command, CancellationToken token = default)
    {
        int offset = (command.Page - 1) * command.PageSize;

        return ordersRepository.ListAsync(
            order => order.CreatedAt,
            OrderSorting.Descending,
            order => new OrderSummaryDto(order.Id, order.Content, order.CreatedAt),
            offset,
            command.PageSize,
            token);
    }

    public async Task<OrderDetailsResult?> GetOrderDetailsAsync(OrderDetailsCommand command, CancellationToken token = default)
    {
        Order? order = await ordersRepository.GetAsync(command.Id, token);
        if (order == null)
        {
            return null;
        }

        return new OrderDetailsResult(
            order.Id,
            order.Content,
            order.Files.ToDictionary(file => file.Id, file => file.Name),
            order.CreatedAt);
    }
}
