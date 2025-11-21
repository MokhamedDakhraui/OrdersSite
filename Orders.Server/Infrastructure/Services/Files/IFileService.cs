namespace Orders.Server.Infrastructure.Services.Files;

public interface IFileService
{
    Task<Guid> CreateDetachedFileAsync(CreateFileRequest request, CancellationToken token = default);

    Task<OrderFileMetadata?> GetFileMetadataAsync(Guid fileId, CancellationToken token = default);
    
    Task<(string FileName, Stream Stream)?> OpenReadStreamAsync(Guid fileId, CancellationToken token = default);
}
