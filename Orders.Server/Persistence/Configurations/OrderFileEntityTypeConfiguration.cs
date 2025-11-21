using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Orders.Server.Domain;

namespace Orders.Server.Persistence.Configurations;

public class OrderFileEntityTypeConfiguration : IEntityTypeConfiguration<OrderFile>
{
    public void Configure(EntityTypeBuilder<OrderFile> builder)
    {
        builder.ToTable("Files");

        builder.HasKey(file => file.Id);

        builder
            .Property(file => file.Id)
            .HasMaxLength(256);

        builder
            .Property(file => file.Name)
            .HasMaxLength(256)
            .IsRequired();

        var ordersMetadata = builder.Navigation(order => order.Orders).Metadata;

        ordersMetadata.SetField("_orders");
        ordersMetadata.SetPropertyAccessMode(PropertyAccessMode.Field);
    }
}
