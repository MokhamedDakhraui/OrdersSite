namespace Orders.Server.Infrastructure.Services.Files;

public record CreateFileRequest(string FileName, Stream Stream);
