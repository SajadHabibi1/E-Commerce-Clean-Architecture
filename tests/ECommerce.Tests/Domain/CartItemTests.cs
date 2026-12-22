using ECommerce.Domain.Entities;
using ECommerce.Domain.Exceptions;

namespace ECommerce.Tests.Domain
{
    public class CartItemTests
    {
        private static CartItem CreateCartItem(int quantity = 10, decimal unitPrice = 1000m)
        {
            return new CartItem(
                Guid.NewGuid(),
                Guid.NewGuid(),
                Guid.NewGuid(),
                quantity,
                unitPrice
            );
        }

        [Fact]
        public void Constructor_ShouldCreateCartItem_WhenDataIsValid()
        {
            // Arrange
            var cartId = Guid.NewGuid();
            var productId = Guid.NewGuid();
            var productVariantId = Guid.NewGuid();
            var quantity = 10;
            var unitPrice = 1000m;

            // Act
            var cartItem = new CartItem(
                cartId,
                productId,
                productVariantId,
                quantity,
                unitPrice
            );

            // Assert
            Assert.Equal(cartId, cartItem.CartId);
            Assert.Equal(productId, cartItem.ProductId);
            Assert.Equal(productVariantId, cartItem.ProductVariantId);
            Assert.Equal(quantity, cartItem.Quantity);
            Assert.Equal(unitPrice, cartItem.UnitPrice);
            Assert.NotEqual(default, cartItem.CreatedAt);
            Assert.Null(cartItem.UpdatedAt);
        }

        [Fact]
        public void Constructor_ShouldThrowException_WhenCartIdIsEmpty()
        {
            // Act & Assert
            Assert.Throws<DomainException>(() =>
            new CartItem(
                Guid.Empty,
                Guid.NewGuid(),
                Guid.NewGuid(),
                10,
                1000m
            ));
        }

        [Fact]
        public void Constructor_ShouldThrowException_WhenProductIdIsEmpty()
        {
            // Act & Assert
            Assert.Throws<DomainException>(() =>
            new CartItem(
                Guid.NewGuid(),
                Guid.Empty,
                Guid.NewGuid(),
                10,
                1000m
            ));
        }

        [Fact]
        public void Constructor_ShouldThrowException_WhenProductVariantIsEmpty()
        {
            // Act & Assert
            Assert.Throws<DomainException>(() =>
            new CartItem(
                Guid.NewGuid(),
                Guid.NewGuid(),
                Guid.Empty,
                10,
                1000
            ));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-10)]
        public void Constructor_ShouldThrowException_WhenQuantityIsZeroOrNegative(int quantity)
        {
            // Act & Assert
            Assert.Throws<DomainException>(() =>
            CreateCartItem(quantity: quantity));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1000)]
        public void Constructor_ShouldThrowException_WhenUnitPriceIsZeroOrNegative(int unitPrice)
        {
            // Act & Assert
            Assert.Throws<DomainException>(() =>
            CreateCartItem(unitPrice: unitPrice));
        }

        [Fact]
        public void ChangeQuantity_ShouldUpdateQuantity_WhenQuantityIsValid()
        {
            // Arrange
            var cartItem = CreateCartItem();

            // Act
            cartItem.ChangeQuantity(5);

            // Assert
            Assert.Equal(5, cartItem.Quantity);
            Assert.NotNull(cartItem.UpdatedAt);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-10)]
        public void ChangeQuantity_ShouldThrowException_WhenQuantityIsZeroOrNegative(int quantity)
        {
            // Arrange
            var cartItem = CreateCartItem();

            // Act & Assert
            Assert.Throws<DomainException>(() =>
            cartItem.ChangeQuantity(quantity)
            );
        }
    }
}
