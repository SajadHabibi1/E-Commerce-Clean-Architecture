using ECommerce.Application.Commands;
using ECommerce.Application.Common;
using ECommerce.Domain.Entities;
using ECommerce.Domain.ValueObjects;
using ECommerce.Tests.Fakes;

namespace ECommerce.Tests.Application.Orders
{
    public class CheckoutOrderHandlerTests
    {
        private readonly FakeCartRepository _cartRepository = new();
        private readonly FakeProductRepository _productRepository = new();
        private readonly FakeOrderRepository _orderRepository = new();
        private readonly CheckoutOrderHandler _handler;
        private readonly Guid _customerId = Guid.NewGuid();

        public CheckoutOrderHandlerTests()
        {
            _handler = new CheckoutOrderHandler(_cartRepository, _productRepository, _orderRepository);
        }

        [Fact]
        public async Task HandleAsync_ShouldCreateOrderReduceStockAndClearCart_WhenCartIsValid()
        {
            // Arrange
            var product = AddProduct();
            var variant = product.AddVariant("LAP-15-BLK", "15", "Black", new Money(1200m, "SEK"), 5);
            var cart = AddCart();
            cart.AddItem(new CartItem(cart.Id, product.Id, variant.Id, 2, 1200m));

            // Act
            var result = await _handler.HandleAsync(CreateCommand());

            // Assert
            Assert.True(result.IsSuccess);

            var order = Assert.Single(_orderRepository.Orders);
            Assert.Equal(order.Id, result.Value);
            Assert.Equal(_customerId, order.CustomerId);
            Assert.Equal(2400m, order.TotalAmount);

            var orderItem = Assert.Single(order.OrderItems);
            Assert.Equal(variant.Id, orderItem.ProductVariantId);
            Assert.Equal(2, orderItem.Quantity);

            Assert.Equal(3, variant.StockQuantity);
            Assert.Empty(cart.CartItems);
        }

        [Fact]
        public async Task HandleAsync_ShouldUseCurrentVariantPrice_WhenCartPriceIsOutdated()
        {
            // Arrange
            var product = AddProduct();
            var variant = product.AddVariant("LAP-15-BLK", "15", "Black", new Money(1200m, "SEK"), 5);
            var cart = AddCart();
            cart.AddItem(new CartItem(cart.Id, product.Id, variant.Id, 1, 1000m));

            // Act
            var result = await _handler.HandleAsync(CreateCommand());

            // Assert
            Assert.True(result.IsSuccess);
            var order = Assert.Single(_orderRepository.Orders);
            Assert.Equal(1200m, order.TotalAmount);
        }

        [Fact]
        public async Task HandleAsync_ShouldReturnNotFound_WhenCartDoesNotExist()
        {
            // Act
            var result = await _handler.HandleAsync(CreateCommand());

            // Assert
            Assert.True(result.IsFailure);
            Assert.Equal(ErrorType.NotFound, result.ErrorType);
            Assert.Empty(_orderRepository.Orders);
        }

        [Fact]
        public async Task HandleAsync_ShouldReturnFailure_WhenCartIsEmpty()
        {
            // Arrange
            AddCart();

            // Act
            var result = await _handler.HandleAsync(CreateCommand());

            // Assert
            Assert.True(result.IsFailure);
            Assert.Equal(ErrorType.Validation, result.ErrorType);
            Assert.Empty(_orderRepository.Orders);
        }

        [Fact]
        public async Task HandleAsync_ShouldReturnNotFound_WhenVariantDoesNotExist()
        {
            // Arrange
            var product = AddProduct();
            var cart = AddCart();
            cart.AddItem(new CartItem(cart.Id, product.Id, Guid.NewGuid(), 1, 1200m));

            // Act
            var result = await _handler.HandleAsync(CreateCommand());

            // Assert
            Assert.True(result.IsFailure);
            Assert.Equal(ErrorType.NotFound, result.ErrorType);
            Assert.Empty(_orderRepository.Orders);
            Assert.Single(cart.CartItems);
        }

        [Fact]
        public async Task HandleAsync_ShouldReturnFailureAndKeepCart_WhenVariantStockIsInsufficient()
        {
            // Arrange
            var product = AddProduct();
            var variant = product.AddVariant("LAP-15-BLK", "15", "Black", new Money(1200m, "SEK"), 1);
            var cart = AddCart();
            cart.AddItem(new CartItem(cart.Id, product.Id, variant.Id, 3, 1200m));

            // Act
            var result = await _handler.HandleAsync(CreateCommand());

            // Assert
            Assert.True(result.IsFailure);
            Assert.Equal(ErrorType.Validation, result.ErrorType);
            Assert.Empty(_orderRepository.Orders);
            Assert.Equal(1, variant.StockQuantity);
            Assert.Single(cart.CartItems);
        }

        private Product AddProduct()
        {
            var product = new Product(
                Guid.NewGuid(),
                "Laptop",
                "Gaming laptop",
                "ART-001",
                "laptop.jpg",
                new Money(1000m, "SEK"),
                10
            );
            _productRepository.Products.Add(product);
            return product;
        }

        private Cart AddCart()
        {
            var cart = new Cart(_customerId);
            _cartRepository.Carts.Add(cart);
            return cart;
        }

        private CheckoutOrderCommand CreateCommand()
        {
            return new CheckoutOrderCommand(
                _customerId,
                "Storgatan 1",
                "Stockholm",
                "11122",
                "Sweden",
                "Storgatan 1",
                "Stockholm",
                "11122",
                "Sweden"
            );
        }
    }
}
