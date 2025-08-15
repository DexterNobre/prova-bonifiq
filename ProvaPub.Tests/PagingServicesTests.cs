using System.Linq;
using System.Threading.Tasks;
using ProvaPub.Services;
using Xunit;

namespace ProvaPub.Tests;

public class PagingServicesTests
{
    [Fact]
    public void ProductService_page1_and_page2_are_distinct_with_correct_flags()
    {
        var ctx = TestHelpers.CreateContext(nameof(ProductService_page1_and_page2_are_distinct_with_correct_flags));
        var svc = new ProductService(ctx);

        var p1 = svc.ListProducts(1);
        var p2 = svc.ListProducts(2);

        Assert.Equal(20, p1.TotalCount);
        Assert.True(p1.HasNext);
        Assert.Equal(10, p1.Products.Count);
        Assert.Equal(1, p1.Products.First().Id);
        Assert.Equal(10, p1.Products.Last().Id);

        Assert.Equal(20, p2.TotalCount);
        Assert.False(p2.HasNext);
        Assert.Equal(10, p2.Products.Count);
        Assert.Equal(11, p2.Products.First().Id);
        Assert.Equal(20, p2.Products.Last().Id);
    }

    [Fact]
    public void CustomerService_page1_and_page2_are_distinct_with_correct_flags()
    {
        var ctx = TestHelpers.CreateContext(nameof(CustomerService_page1_and_page2_are_distinct_with_correct_flags));
        var clock = new TestClock(System.DateTime.UtcNow);
        var svc = new CustomerService(ctx, clock);

        var p1 = svc.ListCustomers(1);
        var p2 = svc.ListCustomers(2);

        Assert.Equal(20, p1.TotalCount);
        Assert.True(p1.HasNext);
        Assert.Equal(10, p1.Customers.Count);
        Assert.Equal(1, p1.Customers.First().Id);
        Assert.Equal(10, p1.Customers.Last().Id);

        Assert.Equal(20, p2.TotalCount);
        Assert.False(p2.HasNext);
        Assert.Equal(10, p2.Customers.Count);
        Assert.Equal(11, p2.Customers.First().Id);
        Assert.Equal(20, p2.Customers.Last().Id);
    }

    [Fact]
    public void Page_zero_normalizes_to_one()
    {
        var ctx = TestHelpers.CreateContext(nameof(Page_zero_normalizes_to_one));
        var productSvc = new ProductService(ctx);
        var customerSvc = new CustomerService(ctx, new TestClock(System.DateTime.UtcNow));

        var p = productSvc.ListProducts(0);
        var c = customerSvc.ListCustomers(0);

        Assert.Equal(10, p.Products.Count);
        Assert.Equal(10, c.Customers.Count);
    }
}
