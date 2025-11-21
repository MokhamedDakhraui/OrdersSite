namespace Orders.Server.Domain;

public class OrderFile
{
    public Guid Id { get; private set; }

    public string Name { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public Guid? OrderId { get; private set; }

    /// <summary>
    /// EF Core ctor.
    /// </summary>
    private OrderFile()
    {
        Name = string.Empty;
    }

    public OrderFile(Guid id, string name, DateTime createdAt, Guid? orderId = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentNullException(nameof(name));
        }

        Id = id;
        Name = name;
        CreatedAt = createdAt;
        OrderId = orderId;
    }

    internal void AttachToOrder(Guid orderId)
    {
        if (OrderId != null && OrderId != orderId)
        {
            throw new InvalidOperationException(
                $"File has already been attached to different order ({OrderId} cannot be overwritten with {orderId}).");
        }

        OrderId = orderId;
    }

    internal void DetachFromOrder()
    {
        OrderId = null;
    }
}
