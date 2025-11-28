namespace Orders.Server.Infrastructure.Services.Files;

public record CreateFileCommand(string FileName, string ContentType, Stream Stream);
