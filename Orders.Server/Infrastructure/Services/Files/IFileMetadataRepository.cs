using Orders.Server.Domain;
using System.Linq.Expressions;

namespace Orders.Server.Infrastructure.Services.Files;

public interface IFileMetadataRepository
{
    OrderFile CreateDetached(Guid guid, string fileName, string contentType);
    void Delete(OrderFile file);

    Task<int> DeleteFilesAsync(
        Expression<Func<OrderFile, bool>> filter,
        CancellationToken token = default);

    Task<IReadOnlyCollection<TResult>> GetFilesAsync<TResult>(
        Expression<Func<OrderFile, bool>> filter,
        Expression<Func<OrderFile, TResult>> selector,
        CancellationToken token = default);
    
    Task SaveChangesAsync(CancellationToken token = default);
}
