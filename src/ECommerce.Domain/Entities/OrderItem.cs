using ECommerce.Domain.Exceptions;

namespace ECommerce.Domain.Entities
{
    public class OrderItem
    {
        public Guid Id { get; private set; }
        public Guid OrderId { get; private set; }
        public Guid ProductId { get; private set; }
        public Guid ProductVariantId { get; private set; }
        public string ProductName { get; private set; } = null!;
        public string ArticleNumber { get; private set; } = null!;
        public string Sku { get; private set; } = null!;
        public string? Size { get; private set; }
        public string? Color { get; private set; }
        public int Quantity { get; private set; }
        public decimal UnitPrice { get; private set; }
        public decimal TotalPrice { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }

        private OrderItem() { }
       public OrderItem(Guid orderId, Product product, ProductVariant variant, int quantity)
        {
            EnsureValid(orderId, product, variant, quantity);

            Id = Guid.NewGuid();
            OrderId = orderId;
            ProductId = product.Id;
            ProductVariantId = variant.Id;
            ProductName = product.Name;
            ArticleNumber = product.ArticleNumber;
            Sku = variant.Sku;
            Size = variant.Size;
            Color = variant.Color;
            Quantity = quantity;
            UnitPrice = variant.Price.Amount;
            TotalPrice = quantity * UnitPrice;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = null;
        }

        private static void EnsureValid(Guid orderId, Product product, ProductVariant variant, int quantity)
        {
            if (orderId == Guid.Empty)
            {
                throw new DomainException("OrderId is required");
            }

            if (product is null)
            {
                throw new DomainException("Product is required");
            }

            if (variant is null)
            {
                throw new DomainException("ProductVariant is required");
            }
            
            if (variant.ProductId != product.Id)
            {
                throw new DomainException("ProductVariant does not belong to the product");
            }

            if (quantity <= 0)
            {
                throw new DomainException("Quantity must be greater than 0");
            }
        }
    }
}