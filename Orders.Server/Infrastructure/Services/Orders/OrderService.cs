using Orders.Server.Domain;
using Orders.Server.Infrastructure.Exceptions;
using Orders.Server.Infrastructure.Services.Files;

namespace Orders.Server.Infrastructure.Services.Orders;

public class OrdersService(
    ILogger<OrdersService> logger,
    IOrdersRepository ordersRepository,
    IFileMetadataRepository fileRepository) : IOrdersService
{
    public async Task<Guid> CreateOrderAsync(CreateOrderRequest request, CancellationToken token = default)
    {
        var fileIds = new HashSet<Guid>(request.Files);

        IReadOnlyCollection<OrderFile> files = await fileRepository.GetFilesAsync(
            file => fileIds.Contains(file.Id),
            file => file,
            token);

        if (files.Count != fileIds.Count)
        {
            var missingFileIds = fileIds.Except(files.Select(file => file.Id));
            throw new OrderFilesNotFoundException(missingFileIds);
        }

        var order = new Order(Guid.NewGuid(), DateTime.UtcNow, request.Content, files);

        ordersRepository.Add(order);

        await ordersRepository.SaveChangesAsync(token);

        logger.LogInformation("Created order {OrderId}", order.Id);

        return order.Id;
    }

    public Task<PagedResult<OrderSummaryDto>> ListOrdersAsync(OrdersListRequest request, CancellationToken token = default)
    {
        int offset = (request.Page - 1) * request.PageSize;

        return ordersRepository.ListAsync(
            order => order.CreatedAt,
            OrderSorting.Descending,
            order => new OrderSummaryDto(order.Id, order.CreatedAt),
            offset,
            request.PageSize,
            token);
    }

    public async Task<OrderDetailsResult?> GetOrderDetailsAsync(OrderDetailsRequest request, CancellationToken token = default)
    {
        Order? order = await ordersRepository.GetAsync(request.Id, token);
        if (order == null)
        {
            return null;
        }

        return new OrderDetailsResult(
            order.Id,
            order.Content,
            order.Files.ToDictionary(file => file.Id, file => file.Name));
    }
}
