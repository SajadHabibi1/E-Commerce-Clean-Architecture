using ECommerce.Domain.Entities;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.ValueObjects;

namespace ECommerce.Tests.Domain
{
    public class OrderItemTests
    {
        private static Product CreateProduct(string articleNumber = "ART-001")
        {
            return new Product(
                Guid.NewGuid(),
                "Laptop",
                "Gaming laptop",
                articleNumber,
                "laptop.jpg",
                new Money(1000m, "SEK"),
                10
            );
        }

        [Fact]
        public void Constructor_ShouldCopyProductAndVariantData_WhenDataIsValid()
        {
            // Arrange
            var orderId = Guid.NewGuid();
            var product = CreateProduct();
            var variant = product.AddVariant("LAP-15-BLK", "15", "Black", new Money(1200m, "SEK"), 5);

            // Act
            var orderItem = new OrderItem(orderId, product, variant, 2);

            // Assert
            Assert.Equal(orderId, orderItem.OrderId);
            Assert.Equal(product.Id, orderItem.ProductId);
            Assert.Equal(variant.Id, orderItem.ProductVariantId);
            Assert.Equal("Laptop", orderItem.ProductName);
            Assert.Equal("ART-001", orderItem.ArticleNumber);
            Assert.Equal("LAP-15-BLK", orderItem.Sku);
            Assert.Equal("15", orderItem.Size);
            Assert.Equal("Black", orderItem.Color);
            Assert.Equal(2, orderItem.Quantity);
            Assert.NotEqual(default, orderItem.CreatedAt);
            Assert.Null(orderItem.UpdatedAt);
        }

        [Fact]
        public void Constructor_ShouldUseVariantPrice_WhenCalculatingTotalPrice()
        {
            // Arrange
            var product = CreateProduct();
            var variant = product.AddVariant("LAP-15-BLK", "15", "Black", new Money(1200m, "SEK"), 5);

            // Act
            var orderItem = new OrderItem(Guid.NewGuid(), product, variant, 2);

            // Assert
            Assert.Equal(1200m, orderItem.UnitPrice);
            Assert.Equal(2400m, orderItem.TotalPrice);
        }

        [Fact]
        public void Constructor_ShouldAllowEmptySizeAndColor_WhenVariantHasNone()
        {
            // Arrange
            var product = CreateProduct();
            var variant = product.AddVariant("LAP-ONE", null, null, new Money(1200m, "SEK"), 5);

            // Act
            var orderItem = new OrderItem(Guid.NewGuid(), product, variant, 1);

            // Assert
            Assert.Null(orderItem.Size);
            Assert.Null(orderItem.Color);
        }

        [Fact]
        public void Constructor_ShouldThrowException_WhenOrderIdIsEmpty()
        {
            // Arrange
            var product = CreateProduct();
            var variant = product.AddVariant("LAP-15-BLK", "15", "Black", new Money(1200m, "SEK"), 5);

            // Act & Assert
            Assert.Throws<DomainException>(() =>
            new OrderItem(Guid.Empty, product, variant, 1));
        }

        [Fact]
        public void Constructor_ShouldThrowException_WhenProductIsNull()
        {
            // Arrange
            var product = CreateProduct();
            var variant = product.AddVariant("LAP-15-BLK", "15", "Black", new Money(1200m, "SEK"), 5);

            // Act & Assert
            Assert.Throws<DomainException>(() =>
            new OrderItem(Guid.NewGuid(), null!, variant, 1));
        }

        [Fact]
        public void Constructor_ShouldThrowException_WhenVariantIsNull()
        {
            // Arrange
            var product = CreateProduct();

            // Act & Assert
            Assert.Throws<DomainException>(() =>
            new OrderItem(Guid.NewGuid(), product, null!, 1));
        }

        [Fact]
        public void Constructor_ShouldThrowException_WhenVariantBelongsToAnotherProduct()
        {
            // Arrange
            var laptop = CreateProduct("ART-001");
            var mouse = CreateProduct("ART-002");
            var mouseVariant = mouse.AddVariant("MOU-BLK", null, "Black", new Money(500m, "SEK"), 5);

            // Act & Assert
            Assert.Throws<DomainException>(() =>
            new OrderItem(Guid.NewGuid(), laptop, mouseVariant, 1));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-10)]
        public void Constructor_ShouldThrowException_WhenQuantityIsZeroOrNegative(int quantity)
        {
            // Arrange
            var product = CreateProduct();
            var variant = product.AddVariant("LAP-15-BLK", "15", "Black", new Money(1200m, "SEK"), 5);

            // Act & Assert
            Assert.Throws<DomainException>(() =>
            new OrderItem(Guid.NewGuid(), product, variant, quantity));
        }
    }
}
