namespace Orders.Server.Infrastructure.Services.Files;

public interface IFileStorage
{
    Task<Guid> CreateAsync(Stream stream, CancellationToken token = default);

    Task<Stream> GetAsync(Guid fileId, CancellationToken token = default);

    Task DeleteAsync(Guid fileId, CancellationToken token = default);
}
