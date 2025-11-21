using Microsoft.Extensions.Options;

namespace Orders.Server.Infrastructure.Services.Files;

public class FileCleanupService(
    ILogger<FileCleanupService> logger,
    IOptionsMonitor<FileCleanupConfiguration> options,
    IServiceProvider services) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var cts = CancellationTokenSource.CreateLinkedTokenSource(stoppingToken);
        FileCleanupConfiguration configuration = options.CurrentValue;

        options.OnChange((config) =>
        {
            configuration = config;
            cts.Cancel();
            cts.Dispose();
            cts = CancellationTokenSource.CreateLinkedTokenSource(stoppingToken);
            logger.LogInformation("Configuration is changed");
        });

        while (!stoppingToken.IsCancellationRequested)
        {
            DateTime threshold = DateTime.UtcNow - configuration.ExpirationTime;

            using (IServiceScope scope = services.CreateScope())
            {
                var fileStorage = scope.ServiceProvider.GetRequiredService<IFileStorage>();
                var fileRepository = scope.ServiceProvider.GetRequiredService<IFileMetadataRepository>();

                var expiredFileIds = await fileRepository.GetFilesAsync(
                    file => file.Orders.Count == 0 && file.CreatedAt < threshold,
                    file => file.Id,
                    stoppingToken);

                var removedFileIds = new HashSet<Guid>(expiredFileIds.Count);
                foreach (var expiredFileId in expiredFileIds)
                {
                    if (stoppingToken.IsCancellationRequested)
                    {
                        break;
                    }

                    try
                    {
                        await fileStorage.DeleteAsync(expiredFileId, CancellationToken.None);
                        removedFileIds.Add(expiredFileId);
                    }
                    catch (Exception ex)
                    {
                        logger.LogWarning(ex, "Unable to remove expired file {FileId} from storage.", expiredFileId);
                    }
                }

                if (removedFileIds.Count > 0)
                {
                    await fileRepository.DeleteFilesAsync(
                        file => removedFileIds.Contains(file.Id),
                        CancellationToken.None);
                }

                logger.LogInformation(
                    "Removed {Count} out of {Total} expired files ({RemovedFiles})",
                    removedFileIds.Count,
                    expiredFileIds.Count,
                    removedFileIds);
            }

            try
            {
                await Task.Delay(configuration.CheckInterval, cts.Token);
            }
            catch (TaskCanceledException)
            {
                continue;
            }
        }
    }
}
