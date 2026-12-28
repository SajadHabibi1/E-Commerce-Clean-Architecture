using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Persistence.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.ToTable("Orders");

            builder.HasKey(o => o.Id);
            
            builder.Property(o => o.OrderNumber)
            .IsRequired()
            .HasMaxLength(50);

            builder.Property(o => o.TotalAmount)
            .HasPrecision(18, 2);

            builder.OwnsOne(o => o.ShippingAddress, address =>
            {
                address.Property(a => a.Street).IsRequired().HasMaxLength(200);
                address.Property(a => a.City).IsRequired().HasMaxLength(100);
                address.Property(a => a.PostalCode).IsRequired().HasMaxLength(20);
                address.Property(a => a.Country).IsRequired().HasMaxLength(100);
            });

            builder.OwnsOne(o => o.BillingAddress, address =>
            {
                address.Property(a => a.Street).IsRequired().HasMaxLength(200);
                address.Property(a => a.City).IsRequired().HasMaxLength(100);
                address.Property(a => a.PostalCode).IsRequired().HasMaxLength(20);
                address.Property(a => a.Country).IsRequired().HasMaxLength(100);
            });

            builder.HasIndex(o => o.OrderNumber)
            .IsUnique();

            builder.HasMany(o => o.OrderItems)
            .WithOne()
            .HasForeignKey(oi => oi.OrderId);
        }
    }
}