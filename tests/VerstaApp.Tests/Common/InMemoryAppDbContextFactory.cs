using Microsoft.EntityFrameworkCore;
using VerstaApp.Application.Abstractions;
using VerstaApp.Domain.Orders;

namespace VerstaApp.Tests.Common;

public sealed class TestAppDbContext : DbContext, IAppDbContext
{
    public TestAppDbContext(DbContextOptions<TestAppDbContext> options) : base(options)
    {
    }

    public DbSet<Order> Orders => Set<Order>();
}

public static class InMemoryAppDbContextFactory
{
    public static TestAppDbContext Create()
    {
        var options = new DbContextOptionsBuilder<TestAppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new TestAppDbContext(options);
    }
}
