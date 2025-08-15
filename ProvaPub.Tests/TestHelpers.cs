using System;
using Microsoft.EntityFrameworkCore;    
using ProvaPub.Repository;

namespace ProvaPub.Tests;
public static class TestHelpers
{
    public static TestDbContext CreateContext(string? name = null)
    {
        var options = new DbContextOptionsBuilder<TestDbContext>()
            .UseInMemoryDatabase(name ?? Guid.NewGuid().ToString())
            .EnableSensitiveDataLogging().Options;

        var ctx = new TestDbContext(options);
        ctx.Database.EnsureCreated();
        return ctx;
    }
}
