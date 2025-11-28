namespace Orders.Server.Infrastructure.Services.Files;

public record DownloadFileResult(string FileName, string ContentType, Stream Stream);