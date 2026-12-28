using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Persistence.Configurations
{
    public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.ToTable("OrderItems");

            builder.HasKey(oi => oi.Id);

            builder.Property(oi => oi.ProductName)
            .IsRequired()
            .HasMaxLength(100);

            builder.Property(oi => oi.ArticleNumber)
            .IsRequired();

            builder.Property(oi => oi.Sku)
            .IsRequired()
            .HasMaxLength(64);

            builder.Property(oi => oi.Size)
            .HasMaxLength(20);

            builder.Property(oi => oi.Color)
            .HasMaxLength(50);

            builder.Property(oi => oi.UnitPrice)
            .HasPrecision(18, 2);

            builder.Property(oi => oi.TotalPrice)
            .HasPrecision(18, 2);
        }
    }
}