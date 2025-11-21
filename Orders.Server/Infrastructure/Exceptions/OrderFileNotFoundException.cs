namespace Orders.Server.Infrastructure.Exceptions;

public sealed class OrderFilesNotFoundException(IEnumerable<Guid> missingIds)
    : Exception($"Some files are missing: {string.Join(", ", missingIds)}")
{
    public IReadOnlyCollection<Guid> MissingFileIds { get; } = missingIds.ToArray();
}
