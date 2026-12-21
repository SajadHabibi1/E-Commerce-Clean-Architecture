using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Persistence.Configurations
{
    public class ProductVariantConfiguration: IEntityTypeConfiguration<ProductVariant>
    {
        public void Configure(EntityTypeBuilder<ProductVariant> builder)
        {
            builder.HasKey(v => v.Id);

            builder.ToTable("ProductVariants");

            builder.Property(v => v.Sku)
            .IsRequired()
            .HasMaxLength(64);

            builder.HasIndex(v => v.Sku)
            .IsUnique();

            builder.Property(v => v.Size)
            .HasMaxLength(20);

            builder.Property(v =>v.Color)
            .HasMaxLength(50);

            builder.OwnsOne(v => v.Price, price =>
            {
                price.Property(m => m.Amount)
                .HasColumnName("Price_Amount")
                .HasPrecision(18, 2);

                price.Property(m => m.Currency)
                .HasColumnName("Price_Currency")
                .HasMaxLength(3)
                .IsRequired();
            });
        }
    }
}