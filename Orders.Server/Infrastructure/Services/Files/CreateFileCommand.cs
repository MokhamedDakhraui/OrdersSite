namespace Orders.Server.Infrastructure.Services.Files;

public record CreateFileCommand(string FileName, Stream Stream);
