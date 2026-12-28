using ECommerce.Domain.Entities;
using ECommerce.Domain.ValueObjects;
using ECommerce.Infrastructure.Persistence;
using ECommerce.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Tests.Infrastructure
{
    public class OrderRepositoryTests
    {
        private readonly string _databaseName = Guid.NewGuid().ToString();

        [Fact]
        public async Task GetByIdAsync_ShouldReturnOrderWithItemsAndAddresses_WhenOrderExists()
        {
            // Arrange
            var order = CreateOrderWithItem();

            using (var saveContext = CreateDbContext())
            {
                await new OrderRepository(saveContext).AddAsync(order);
            }

            // Act
            using var readContext = CreateDbContext();
            var result = await new OrderRepository(readContext).GetByIdAsync(order.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("ORD-001", result.OrderNumber);
            Assert.Equal(2400m, result.TotalAmount);
            Assert.Equal("Shipping street 1", result.ShippingAddress.Street);
            Assert.Equal("Billing street 2", result.BillingAddress.Street);

            var item = Assert.Single(result.OrderItems);
            Assert.Equal("LAP-15-BLK", item.Sku);
            Assert.Equal(2, item.Quantity);
            Assert.Equal(1200m, item.UnitPrice);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnNull_WhenOrderDoesNotExist()
        {
            // Arrange
            using var context = CreateDbContext();
            var repository = new OrderRepository(context);

            // Act
            var result = await repository.GetByIdAsync(Guid.NewGuid());

            // Assert
            Assert.Null(result);
        }

        // Every context in one test shares the same database name,
        // so a new context can read what another one saved.
        private ECommerceDbContext CreateDbContext()
        {
            var options = new DbContextOptionsBuilder<ECommerceDbContext>()
                .UseInMemoryDatabase(_databaseName)
                .Options;

            return new ECommerceDbContext(options);
        }

        private static Order CreateOrderWithItem()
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
            var variant = product.AddVariant("LAP-15-BLK", "15", "Black", new Money(1200m, "SEK"), 5);

            var order = new Order(
                Guid.NewGuid(),
                "ORD-001",
                new Address("Shipping street 1", "Stockholm", "11122", "Sweden"),
                new Address("Billing street 2", "Uppsala", "75310", "Sweden")
            );
            order.AddOrderItem(new OrderItem(order.Id, product, variant, 2), product);

            return order;
        }
    }
}
