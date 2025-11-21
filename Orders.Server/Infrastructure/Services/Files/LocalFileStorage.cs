using System.IO.IsolatedStorage;

namespace Orders.Server.Infrastructure.Services.Files;

public class LocalFileStorage(IsolatedStorageFile isolatedStorage) : IFileStorage
{
    public async Task<Guid> CreateAsync(Stream stream, CancellationToken token = default)
    {
        Guid fileId = Guid.NewGuid();

        using Stream fileStream = isolatedStorage.CreateFile(fileId.ToString());
        await stream.CopyToAsync(fileStream, token);

        return fileId;
    }

    public Task<Stream> GetAsync(Guid fileId, CancellationToken token = default)
    {
        string fileName = fileId.ToString();

        IsolatedStorageFileStream fileStream = isolatedStorage.OpenFile(fileName, FileMode.Open)
            ?? throw new FileNotFoundException("File is missing in isolated storage", fileName);

        return Task.FromResult<Stream>(fileStream);
    }

    public Task DeleteAsync(Guid fileId, CancellationToken token = default)
    {
        string fileName = fileId.ToString();

        isolatedStorage.DeleteFile(fileName);

        return Task.CompletedTask;
    }
}
