using ECommerce.Domain.Exceptions;
using ECommerce.Domain.ValueObjects;

namespace ECommerce.Domain.Entities
{
    public sealed class ProductVariant
    {
        public Guid Id { get; private set; }
        public Guid ProductId { get; private set; }
        public string Sku { get; private set; } = null!;
        public string? Size { get; private set; }
        public string? Color { get; private set; }
        public Money Price { get; private set; } = null!;
        public int StockQuantity { get; private set; }
        public bool IsActive { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }

        private ProductVariant() { }

        internal ProductVariant(
            Guid productId,
            string sku,
            string? size,
            string? color,
            Money price,
            int stockQuantity
        )
        {
            if (productId == Guid.Empty)
            {
                throw new DomainException("ProductId is required");
            }

            if (string.IsNullOrWhiteSpace(sku))
            {
                throw new DomainException("SKU is required");
            }

            var normalizedSku = sku.Trim().ToUpperInvariant();

            if (normalizedSku.Length > 64)
            {
                throw new DomainException("SKU cannot exceed 64 characters");
            }

            var normalizedPrice = ValidateAndNormalizePrice(price);

            if (stockQuantity < 0)
            {
                throw new DomainException("Stock quantity cannot be negative");
            }

            Id = Guid.NewGuid();
            ProductId = productId;
            Sku = normalizedSku;
            Size = string.IsNullOrWhiteSpace(size) ? null : size.Trim();
            Color = string.IsNullOrWhiteSpace(color) ? null : color.Trim();
            Price = normalizedPrice;
            StockQuantity = stockQuantity;
            IsActive = true;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = null;
        }

        private static Money ValidateAndNormalizePrice(Money price)
        {
            if (price is null)
            {
                throw new DomainException("Price is required");
            }

            if (price.Amount <= 0)
            {
                throw new DomainException("Price must be greater than 0");
            }

            if (!string.Equals(
                price.Currency.Trim(), 
                "SEK", 
                StringComparison.OrdinalIgnoreCase
            ))
            {
                throw new DomainException("Currency must be SEK");
            }

            return new Money(price.Amount, "SEK");
        }

        private static void EnsurePositiveQuantity(int quantity)
        {
            if (quantity <= 0)
            {
                throw new DomainException("Quantity must be greater than 0");
            }
        }

        internal void ChangePrice(Money price)
        {
            var normalizedPrice = ValidateAndNormalizePrice(price);

            Price = normalizedPrice;
            UpdatedAt = DateTime.UtcNow;
        }

        internal void IncreaseStock(int quantity)
        {
            EnsurePositiveQuantity(quantity);

            StockQuantity += quantity;
            UpdatedAt = DateTime.UtcNow;
        }

        internal void ReduceStock(int quantity)
        {
            EnsurePositiveQuantity(quantity);

            if (quantity > StockQuantity)
            {
                throw new ProductOutOfStockException(
                    $"Not enough stock for variant '{Sku}'. " +
                    $"Requested: {quantity}, available: {StockQuantity}"
                );
            }

            StockQuantity -= quantity;
            UpdatedAt = DateTime.UtcNow;
        }

        internal void Activate()
        {
            if (IsActive)
            {
                throw new DomainException("Product variant is already active");
            }

            IsActive = true;
            UpdatedAt = DateTime.UtcNow;
        }

        internal void Deactivate()
        {
            if (!IsActive)
            {
                throw new DomainException("Product variant is already inactive");
            }

            IsActive = false;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}