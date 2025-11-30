using Orders.Server.Application.Cqrs.Commands;
using Orders.Server.Application.Features.Files.Queries.DownloadFile;
using Orders.Server.Domain;
using Orders.Server.Infrastructure.Services.Files;

namespace Orders.Server.Application.Features.Files.Commands.UploadFile;

public class UploadFileHandler(
    ILogger<DownloadFileHandler> logger,
    IFileStorage fileStorage,
    IFileMetadataRepository fileRepository) : ICommandHandler<UploadFileCommand, Guid>
{
    public async Task<Guid> HandleAsync(UploadFileCommand command, CancellationToken token = default)
    {
        Guid fileId = await fileStorage.CreateAsync(command.Stream, token);

        try
        {
            OrderFile file = fileRepository.CreateDetached(fileId, command.FileName, command.ContentType);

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
}
