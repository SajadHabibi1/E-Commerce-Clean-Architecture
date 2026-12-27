using ECommerce.Application.Common;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.ValueObjects;

namespace ECommerce.Application.Commands
{
    public sealed class CheckoutOrderHandler
    {
        private readonly ICartRepository _cartRepository;
        private readonly IProductRepository _productRepository;
        private readonly IOrderRepository _orderRepository;

        public CheckoutOrderHandler(
            ICartRepository cartRepository,
            IProductRepository productRepository,
            IOrderRepository orderRepository
        )
        {
            _cartRepository = cartRepository ?? throw new ArgumentNullException(nameof(cartRepository));
            _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));
            _orderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
        }

        public async Task<Result<Guid>> HandleAsync(CheckoutOrderCommand cmd, CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(cmd);

            try
            {
                var cart = await _cartRepository.GetByCustomerIdAsync(cmd.CustomerId, ct);

                if (cart == null)
                {
                    return Result<Guid>.NotFound("Cart not found");
                }

                if (!cart.CartItems.Any())
                {
                    return Result<Guid>.Failure("Cart is empty");
                }

                var shippingAddress = new Address(cmd.ShippingStreet, cmd.ShippingCity, cmd.ShippingPostalCode, cmd.ShippingCountry);
                var billingAddress = new Address(cmd.BillingStreet, cmd.BillingCity, cmd.BillingPostalCode, cmd.BillingCountry);

                var orderNumber = $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
                var order = new Order(cmd.CustomerId, orderNumber, shippingAddress, billingAddress);

                foreach (var cartItem in cart.CartItems)
                {
                    var product = await _productRepository.GetByIdAsync(cartItem.ProductId, ct);
                    if (product == null)
                    {
                        return Result<Guid>.NotFound("Product not found");
                    }

                    var variant = product.Variants.FirstOrDefault(v => v.Id == cartItem.ProductVariantId);

                    if (variant == null)
                    {
                        return Result<Guid>.NotFound("ProductVariant not found");
                    }

                    if (!variant.IsActive)
                    {
                        return Result<Guid>.Failure("Product variant is not available");
                    }

                    var orderItem = new OrderItem(
                        order.Id,
                        product,
                        variant,
                        cartItem.Quantity
                    );
                    order.AddOrderItem(orderItem, product);
                }

                await _orderRepository.AddAsync(order, ct);

                cart.Clear();
                await _cartRepository.UpdateAsync(cart, ct);

                return Result<Guid>.Success(order.Id);
            }
            catch (DomainException ex)
            {
                return Result<Guid>.Failure(ex.Message);
            }
        }
    }
}