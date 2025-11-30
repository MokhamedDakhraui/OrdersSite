namespace Orders.Server.Application.Features.Files.Queries.DownloadFile;

public record DownloadFileResult(string FileName, string ContentType, Stream Stream);