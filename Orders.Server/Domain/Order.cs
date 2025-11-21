using System.Text.Json;

namespace Orders.Server.Domain;

public class Order
{
    private readonly List<OrderFile> _files;

    public Guid Id { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public JsonDocument Content { get; private set; }

    public virtual IReadOnlyCollection<OrderFile> Files => _files.AsReadOnly();

    /// <summary>
    /// EF Core ctor.
    /// </summary>
    private Order()
    {
        _files = [];
        Content = default!;
    }

    public Order(Guid id, DateTime createdAt, JsonDocument content, IReadOnlyCollection<OrderFile> files)
    {
        ArgumentNullException.ThrowIfNull(files);

        Id = id;
        CreatedAt = createdAt;
        Content = content;

        _files = new List<OrderFile>(files.Count);
        foreach (var file in files)
        {
            AttachFile(file);
        }
    }

    private void AttachFile(OrderFile file)
    {
        file.AttachToOrder(this);
        _files.Add(file);
    }
}
