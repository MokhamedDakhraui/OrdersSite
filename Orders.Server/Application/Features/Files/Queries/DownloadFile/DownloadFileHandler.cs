using Orders.Server.Application.Cqrs.Queries;
using Orders.Server.Infrastructure.Services.Files;

namespace Orders.Server.Application.Features.Files.Queries.DownloadFile;

internal record DownloadFileInfo(string FileName, string ContentType);

public class DownloadFileHandler(
    IFileStorage fileStorage,
    IFileMetadataRepository fileRepository) : IQueryHandler<DownloadFileQuery, DownloadFileResult?>
{
    public async Task<DownloadFileResult?> HandleAsync(DownloadFileQuery query, CancellationToken token = default)
    {
        var fileInfos = await fileRepository.GetFilesAsync(
            file => file.Id == query.FileId,
            file => new DownloadFileInfo(file.Name, file.ContentType),
            token);

        if (GetSingleOrDefault(fileInfos, query.FileId) is not DownloadFileInfo fileInfo)
        {
            return null;
        }

        Stream fileStream = await fileStorage.GetAsync(query.FileId, token);

        return new (fileInfo.FileName, fileInfo.ContentType, fileStream);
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
