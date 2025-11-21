namespace Orders.Server.Infrastructure.Services.Files;

public record OrderFileMetadata(Guid Id, string FileName, DateTime CreatedAt, Guid? OrderId);
