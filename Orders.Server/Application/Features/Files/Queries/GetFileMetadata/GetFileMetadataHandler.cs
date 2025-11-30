using Orders.Server.Application.Cqrs.Queries;
using Orders.Server.Infrastructure.Services.Files;

namespace Orders.Server.Application.Features.Files.Queries.GetFileMetadata;

public class GetFileMetadataHandler(IFileMetadataRepository fileRepository) : IQueryHandler<GetFileMetadataQuery, OrderFileMetadata?>
{
    public async Task<OrderFileMetadata?> HandleAsync(GetFileMetadataQuery query, CancellationToken token = default)
    {
        var foundFiles = await fileRepository.GetFilesAsync(
            file => file.Id == query.FileId,
            file => new OrderFileMetadata(file.Id, file.Name, file.CreatedAt),
            token);

        return GetSingleOrDefault(foundFiles, query.FileId);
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
