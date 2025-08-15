using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ProvaPub.Models;
using ProvaPub.Services;
using Xunit;

namespace ProvaPub.Tests;

public class CustomerServiceCanPurchaseTests
{
    [Fact]
    public async Task Throws_when_customerId_is_invalid()
    {
        var ctx = TestHelpers.CreateContext(nameof(Throws_when_customerId_is_invalid));
        var svc = new CustomerService(ctx, new TestClock(new DateTime(2025, 1, 15, 13, 0, 0, DateTimeKind.Utc)));

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => svc.CanPurchase(0, 10m));
    }

    [Fact]
    public async Task Throws_when_purchaseValue_is_invalid()
    {
        var ctx = TestHelpers.CreateContext(nameof(Throws_when_purchaseValue_is_invalid));
        ctx.Customers.Add(new Customer { Name = "Any" });
        await ctx.SaveChangesAsync();

        var svc = new CustomerService(ctx, new TestClock(new DateTime(2025, 1, 15, 13, 0, 0, DateTimeKind.Utc)));

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => svc.CanPurchase(1, 0m));
    }

    [Fact]
    public async Task Throws_when_customer_not_found()
    {
        var ctx = TestHelpers.CreateContext(nameof(Throws_when_customer_not_found));
        var svc = new CustomerService(ctx, new TestClock(new DateTime(2025, 1, 15, 13, 0, 0, DateTimeKind.Utc)));

        await Assert.ThrowsAsync<InvalidOperationException>(() => svc.CanPurchase(999, 10m));
    }

    [Fact]
    public async Task New_customer_can_buy_up_to_100_during_business_hours()
    {
        var ctx = TestHelpers.CreateContext(nameof(New_customer_can_buy_up_to_100_during_business_hours));
        var c = new Customer { Name = "Alice" };
        ctx.Customers.Add(c);
        await ctx.SaveChangesAsync();

        var svc = new CustomerService(ctx, new TestClock(new DateTime(2025, 1, 15, 13, 0, 0, DateTimeKind.Utc)));
        Assert.True(await svc.CanPurchase(c.Id, 100m));
    }

    [Fact]
    public async Task New_customer_over_100_is_denied()
    {
        var ctx = TestHelpers.CreateContext(nameof(New_customer_over_100_is_denied));
        var c = new Customer { Name = "Bob" };
        ctx.Customers.Add(c);
        await ctx.SaveChangesAsync();

        var svc = new CustomerService(ctx, new TestClock(new DateTime(2025, 1, 15, 13, 0, 0, DateTimeKind.Utc)));
        Assert.False(await svc.CanPurchase(c.Id, 101m));
    }

    [Fact]
    public async Task Same_month_second_purchase_is_denied()
    {
        var ctx = TestHelpers.CreateContext(nameof(Same_month_second_purchase_is_denied));
        var c = new Customer { Name = "Carol" };
        ctx.Customers.Add(c);
        await ctx.SaveChangesAsync();

        var clock = new TestClock(new DateTime(2025, 1, 15, 13, 0, 0, DateTimeKind.Utc));
        ctx.Orders.Add(new Order { CustomerId = c.Id, OrderDate = clock.UtcNow.AddDays(-5), Value = 10m });
        await ctx.SaveChangesAsync();

        var svc = new CustomerService(ctx, clock);
        Assert.False(await svc.CanPurchase(c.Id, 10m));
    }

    [Theory]
    [InlineData(2025, 1, 15, 10, 0, true)]  
    [InlineData(2025, 1, 15, 8, 0, true)]   // 08:00 = permitido (limite inferior)
    [InlineData(2025, 1, 15, 7, 59, false)] // antes de 08:00 = nega
    [InlineData(2025, 1, 15, 18, 0, true)]  // 18:00 = permitido (limite superior)
    [InlineData(2025, 1, 15, 19, 0, false)] // >18:00 = nega
    public async Task Business_hours_boundaries(int y, int M, int d, int h, int m, bool expected)
    {
        var ctx = TestHelpers.CreateContext(nameof(Business_hours_boundaries) + Guid.NewGuid());
        var c = new Customer { Name = "Dave" };
        ctx.Customers.Add(c);
        await ctx.SaveChangesAsync();

        var when = new DateTime(y, M, d, h, m, 0, DateTimeKind.Utc);
        var svc = new CustomerService(ctx, new TestClock(when));

        var ok = await svc.CanPurchase(c.Id, 10m);
        Assert.Equal(expected, ok);
    }

    [Theory]
    [InlineData(2025, 1, 18)] // sábado
    [InlineData(2025, 1, 19)] // domingo
    public async Task Weekend_is_denied(int y, int M, int d)
    {
        var ctx = TestHelpers.CreateContext(nameof(Weekend_is_denied) + Guid.NewGuid());
        var c = new Customer { Name = "Eve" };
        ctx.Customers.Add(c);
        await ctx.SaveChangesAsync();

        var when = new DateTime(y, M, d, 13, 0, 0, DateTimeKind.Utc);
        var svc = new CustomerService(ctx, new TestClock(when));

        Assert.False(await svc.CanPurchase(c.Id, 10m));
    }

    [Fact]
    public async Task Existing_customer_with_old_order_can_buy_over_100_if_no_orders_this_month()
    {
        var ctx = TestHelpers.CreateContext(nameof(Existing_customer_with_old_order_can_buy_over_100_if_no_orders_this_month));

       
        var clock = new TestClock(new DateTime(2025, 1, 15, 13, 0, 0, DateTimeKind.Utc));

       
        ctx.Orders.Add(new Order { CustomerId = 1, OrderDate = clock.UtcNow.AddMonths(-2), Value = 50m });
        await ctx.SaveChangesAsync();

        var service = new CustomerService(ctx, clock);

        var ok = await service.CanPurchase(1, 150m);
        Assert.True(ok);
    }


}
