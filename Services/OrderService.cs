using ProvaPub.Models;
using ProvaPub.Repository;
using ProvaPub.Services.Payments;

namespace ProvaPub.Services
{
    public class OrderService
    {
        private readonly TestDbContext _ctx;
        private readonly IDictionary<string, IPaymentProcessor> _processors;

        public OrderService(TestDbContext ctx, IEnumerable<IPaymentProcessor> processors)
        {
            _ctx = ctx;
            _processors = processors.ToDictionary(p => p.Method, StringComparer.OrdinalIgnoreCase);
        }

        public async Task<Order> PayOrder(string paymentMethod, decimal paymentValue, int customerId)
        {
            if (string.IsNullOrWhiteSpace(paymentMethod)) throw new ArgumentException(nameof(paymentMethod));
            if (paymentValue <= 0) throw new ArgumentOutOfRangeException(nameof(paymentValue));

            if (!_processors.TryGetValue(paymentMethod, out var processor))
                throw new NotSupportedException($"Método de pagamento não suportado: {paymentMethod}");

            await processor.ProcessAsync(paymentValue, customerId);

            var order = new Order
            {
                CustomerId = customerId,
                Value = paymentValue,
                OrderDate = DateTime.UtcNow
            };

            return await InsertOrder(order);
        }

        public async Task<Order> InsertOrder(Order order)
        {
            var entry = await _ctx.Orders.AddAsync(order);
            await _ctx.SaveChangesAsync();
            return entry.Entity;
        }
    }
}
