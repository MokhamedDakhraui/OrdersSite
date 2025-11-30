namespace Orders.Server.Domain;

public record PagedResult<T>(
    int Total,
    IReadOnlyCollection<T> Items);
