using System.Net.Mime;

namespace Orders.Server.Domain;

public class OrderFile
{
    public readonly List<Order> _orders;

    public Guid Id { get; private set; }

    public string Name { get; private set; }

    public string ContentType { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public virtual IReadOnlyCollection<Order> Orders => _orders.AsReadOnly();

    /// <summary>
    /// EF Core ctor.
    /// </summary>
    private OrderFile()
    {
        Name = string.Empty;
        ContentType = string.Empty;
        _orders = [];
    }

    public OrderFile(Guid id, string name, string contentType, DateTime createdAt, IReadOnlyCollection<Order>? orders = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentNullException(nameof(name));
        }

        if (string.IsNullOrWhiteSpace(contentType))
        {
            throw new ArgumentNullException(nameof(contentType));
        }

        Id = id;
        Name = name;
        ContentType = contentType;
        CreatedAt = createdAt;
        _orders = orders?.ToList() ?? [];
    }

    internal void AttachToOrder(Order order)
    {
        _orders.Add(order);
    }
}
