using Microsoft.EntityFrameworkCore;
using ProvaPub.Models;
using ProvaPub.Repository;

namespace ProvaPub.Services
{
    public class CustomerService
    {
        private readonly TestDbContext _ctx;
        private readonly IClock _clock;
        private const int PageSize = 10;

        public CustomerService(TestDbContext ctx, IClock clock)
        {
            _ctx = ctx;
            _clock = clock;
        }

        public CustomerList ListCustomers(int page)
        {
            if (page < 1) page = 1;

            var query = _ctx.Customers
                .AsNoTracking()
                .OrderBy(c => c.Id);

            var total = query.Count();

            var items = query
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToList();

            return new CustomerList
            {
                Customers = items,
                TotalCount = total,
                HasNext = page * PageSize < total
            };
        }

        public async Task<bool> CanPurchase(int customerId, decimal purchaseValue)
        {
            if (customerId <= 0) throw new ArgumentOutOfRangeException(nameof(customerId));
            if (purchaseValue <= 0) throw new ArgumentOutOfRangeException(nameof(purchaseValue));

            var customer = await _ctx.Customers.FindAsync(customerId);
            if (customer == null) throw new InvalidOperationException($"Customer Id {customerId} does not exists");

            var baseDate = _clock.UtcNow.AddMonths(-1);
            var ordersInThisMonth = await _ctx.Orders.CountAsync(s => s.CustomerId == customerId && s.OrderDate >= baseDate);
            if (ordersInThisMonth > 0) return false;

            var haveBoughtBefore = await _ctx.Orders.AnyAsync(o => o.CustomerId == customerId);
            if (!haveBoughtBefore && purchaseValue > 100) return false;

            var now = _clock.UtcNow;
            if (now.Hour < 8 || now.Hour > 18 || now.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
                return false;

            return true;
        }

    }
}
