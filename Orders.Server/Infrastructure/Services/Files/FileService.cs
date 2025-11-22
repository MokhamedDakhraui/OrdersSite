using Orders.Server.Domain;

namespace Orders.Server.Infrastructure.Services.Files;

public class FileService(
    ILogger<FileService> logger,
    IFileStorage fileStorage,
    IFileMetadataRepository fileRepository) : IFileService
{
    public async Task<Guid> CreateDetachedFileAsync(CreateFileCommand command, CancellationToken token = default)
    {
        Guid fileId = await fileStorage.CreateAsync(command.Stream, token);

        try
        {
            OrderFile file = fileRepository.CreateDetached(fileId, command.FileName);

            await fileRepository.SaveChangesAsync(token);

            return file.Id;
        }
        catch
        {
            try
            {
                await fileStorage.DeleteAsync(fileId, CancellationToken.None);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Unable to remove redundant files from storage");
            }

            throw;
        }
    }

    public async Task<OrderFileMetadata?> GetFileMetadataAsync(Guid fileId, CancellationToken token = default)
    {
        var foundFiles = await fileRepository.GetFilesAsync(
            file => file.Id == fileId,
            file => new OrderFileMetadata(file.Id, file.Name, file.CreatedAt),
            token);

        return GetSingleOrDefault(foundFiles, fileId);
    }

    public async Task<(string FileName, Stream Stream)?> OpenReadStreamAsync(Guid fileId, CancellationToken token = default)
    {
        IReadOnlyCollection<string> fileNames = await fileRepository.GetFilesAsync(
            file => file.Id == fileId,
            file => file.Name,
            token);

        string? fileName = GetSingleOrDefault(fileNames, fileId);
        if (fileName == null)
        {
            return null;
        }

        Stream fileStream = await fileStorage.GetAsync(fileId, token);

        return (fileName, fileStream);
    }

    private static T? GetSingleOrDefault<T>(IReadOnlyCollection<T> files, Guid fileId)
    {
        return files.Count switch
        {
            0 => default,
            1 => files.First(),
            _ => throw new ApplicationException($"More than one file is associated with id {fileId}."),
        };
    }
}
