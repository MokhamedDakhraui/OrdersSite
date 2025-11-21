using System.IO.IsolatedStorage;

namespace Orders.Server.Infrastructure.Services.Files;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddOrderFileStorage(this IServiceCollection services, IsolatedStorageFile storage)
    {
        services.AddSingleton(storage);
        services.AddScoped<IFileStorage, LocalFileStorage>();
        services.AddScoped<IFileMetadataRepository, FileMetadataRepository>();
        services.AddScoped<IFileService, FileService>();

        services.AddOptions<FileCleanupConfiguration>()
            .BindConfiguration("FileCleanup")
            .ValidateDataAnnotations()
            .ValidateOnStart();
        services.AddHostedService<FileCleanupService>();

        return services;
    }
}
