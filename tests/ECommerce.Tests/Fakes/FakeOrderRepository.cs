using ECommerce.Application.Interfaces;
using ECommerce.Domain.Entities;

namespace ECommerce.Tests.Fakes
{
    public class FakeOrderRepository : IOrderRepository
    {
        public List<Order> Orders { get; } = new();

        public Task<Order?> GetByIdAsync(Guid orderId, CancellationToken ct = default)
        {
            var order = Orders.FirstOrDefault(o => o.Id == orderId);
            return Task.FromResult(order);
        }

        public Task AddAsync(Order order, CancellationToken ct = default)
        {
            Orders.Add(order);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(Order order, CancellationToken ct = default)
        {
            return Task.CompletedTask;
        }
    }
}
