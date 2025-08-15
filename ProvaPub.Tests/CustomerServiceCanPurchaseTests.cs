using System;
using System.Threading.Tasks;          // <— importante para Task
using ProvaPub.Models;
using ProvaPub.Services;
using Xunit;

namespace ProvaPub.Tests;

public class CustomerServiceCanPurchaseTests
{
    [Fact]
    public async Task New_customer_can_buy_up_to_100_during_business_hours()
    {
        var ctx = TestHelpers.CreateContext(nameof(New_customer_can_buy_up_to_100_during_business_hours));
        ctx.Customers.Add(new Customer { Id = 1, Name = "Alice" });
        await ctx.SaveChangesAsync();

        var clock = new TestClock(new System.DateTime(2025, 1, 15, 13, 0, 0, System.DateTimeKind.Utc));
        var service = new CustomerService(ctx, clock);

        var ok = await service.CanPurchase(1, 100m);
        Assert.True(ok);
    }

    [Fact]
    public async Task New_customer_over_100_is_denied()
    {
        var ctx = TestHelpers.CreateContext(nameof(New_customer_over_100_is_denied));
        ctx.Customers.Add(new Customer { Id = 1, Name = "Bob" });
        await ctx.SaveChangesAsync();

        var clock = new TestClock(new System.DateTime(2025, 1, 15, 13, 0, 0, System.DateTimeKind.Utc));
        var service = new CustomerService(ctx, clock);

        var ok = await service.CanPurchase(1, 101m);
        Assert.False(ok);
    }

    [Fact]
    public async Task Same_month_second_purchase_is_denied()
    {
        var ctx = TestHelpers.CreateContext(nameof(Same_month_second_purchase_is_denied));
        ctx.Customers.Add(new Customer { Id = 1, Name = "Carol" });
        ctx.Orders.Add(new Order { CustomerId = 1, OrderDate = System.DateTime.UtcNow.AddDays(-5), Value = 10m });
        await ctx.SaveChangesAsync();

        var clock = new TestClock(new System.DateTime(2025, 1, 15, 13, 0, 0, System.DateTimeKind.Utc));
        var service = new CustomerService(ctx, clock);

        var ok = await service.CanPurchase(1, 10m);
        Assert.False(ok);
    }

    [Fact]
    public async Task Outside_business_hours_is_denied()
    {
        var ctx = TestHelpers.CreateContext(nameof(Outside_business_hours_is_denied));
        ctx.Customers.Add(new Customer { Id = 1, Name = "Dave" });
        await ctx.SaveChangesAsync();

        var clock = new TestClock(new System.DateTime(2025, 1, 16, 0, 30, 0, System.DateTimeKind.Utc));
        var service = new CustomerService(ctx, clock);

        var ok = await service.CanPurchase(1, 10m);
        Assert.False(ok);
    }
}
