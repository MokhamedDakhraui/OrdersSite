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
            .WithOne()
            .HasForeignKey(nameof(OrderFile.OrderId))
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(order => order.Files).Metadata.SetField("_files");

        builder.Metadata.SetPropertyAccessMode(PropertyAccessMode.Field);
    }
}
