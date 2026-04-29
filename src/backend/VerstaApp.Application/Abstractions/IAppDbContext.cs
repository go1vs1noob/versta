using Microsoft.EntityFrameworkCore;
using VerstaApp.Domain.Orders;

namespace VerstaApp.Application.Abstractions;

public interface IAppDbContext
{
    DbSet<Order> Orders { get; }

    Task<int> SaveChangesAsync(CancellationToken ct);
}
