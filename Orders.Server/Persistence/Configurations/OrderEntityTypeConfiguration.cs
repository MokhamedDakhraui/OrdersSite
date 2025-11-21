using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Orders.Server.Domain;
using System.Text.Json;

namespace Orders.Server.Persistence.Configurations;

public class OrderEntityTypeConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Order");

        builder.HasKey(order => order.Id);

        builder
            .Property(order => order.CreatedAt)
            .IsRequired();

        builder
            .Property(order => order.Content)
            .HasConversion(
                (document) => document.RootElement.GetRawText(),
                (text) => JsonDocument.Parse(text, default)
            )
            .HasMaxLength(2000)
            .IsRequired();

        builder
            .HasMany(nameof(Order.Files))
            .WithMany(nameof(OrderFile.Orders))
            .UsingEntity("OrderToFile");

        var filesMetadata = builder.Navigation(order => order.Files).Metadata;

        filesMetadata.SetField("_files");
        filesMetadata.SetPropertyAccessMode(PropertyAccessMode.Field);
    }
}
