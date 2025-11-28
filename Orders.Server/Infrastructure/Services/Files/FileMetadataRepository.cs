using Microsoft.EntityFrameworkCore;
using Orders.Server.Domain;
using Orders.Server.Persistence;
using System.Linq.Expressions;

namespace Orders.Server.Infrastructure.Services.Files;

public class FileMetadataRepository(OrdersContext context) : IFileMetadataRepository
{
    public OrderFile CreateDetached(Guid guid, string fileName, string contentType)
    {
        var file = new OrderFile(guid, fileName, contentType, DateTime.UtcNow);

        context.Add(file);

        return file;
    }

    public void Delete(OrderFile file)
    {
        context.Remove(file);
    }

    public async Task<IReadOnlyCollection<TResult>> GetFilesAsync<TResult>(
        Expression<Func<OrderFile, bool>> filter,
        Expression<Func<OrderFile, TResult>> selector,
        CancellationToken token = default)
    {
        return await context.Files
            .Where(filter)
            .Select(selector)
            .ToArrayAsync(token);
    }

    public Task<int> DeleteFilesAsync(
        Expression<Func<OrderFile, bool>> filter,
        CancellationToken token = default)
    {
        return context.Files
            .Where(filter)
            .ExecuteDeleteAsync(token);
    }

    public Task SaveChangesAsync(CancellationToken token = default)
    {
        return context.SaveChangesAsync(token);
    }
}
