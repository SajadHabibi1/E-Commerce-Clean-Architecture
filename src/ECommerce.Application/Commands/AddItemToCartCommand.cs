namespace ECommerce.Application.Commands
{
    public sealed record AddItemToCartCommand(
        Guid CustomerId,
        Guid ProductId,
        Guid ProductVariantId,
        int Quantity
    );
}