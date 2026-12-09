using Microsoft.EntityFrameworkCore;
using OnionCustomers.Infrastructure.Persistence;

namespace OnionCustomers.Infrastructure.Tests.Shared;

public abstract class BaseDbContextTests
{
    protected readonly AppDbContext _dbContext = new(
        new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase("TestDb_" + Guid.NewGuid())
            .Options);
}
