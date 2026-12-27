namespace ECommerce.Domain.Exceptions
{
    public class ProductOutOfStockException : DomainException
    {
        public ProductOutOfStockException(string? message) : base(message) {}
    }
}