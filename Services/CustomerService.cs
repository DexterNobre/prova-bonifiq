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

            var exists = await _ctx.Customers.AsNoTracking().AnyAsync(c => c.Id == customerId);
            if (!exists) throw new InvalidOperationException($"Customer Id {customerId} does not exists");

            var now = _clock.UtcNow;

            var baseDate = now.AddMonths(-1);
            var boughtThisMonth = await _ctx.Orders
                .AsNoTracking()
                .AnyAsync(o => o.CustomerId == customerId && o.OrderDate >= baseDate);
            if (boughtThisMonth) return false;

            var hasAnyPastOrder = await _ctx.Orders
                .AsNoTracking()
                .AnyAsync(o => o.CustomerId == customerId);
            if (!hasAnyPastOrder && purchaseValue > 100) return false;

            if (now.Hour < 8 || now.Hour > 18 || now.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
                return false;

            return true;
        }
    }
}
