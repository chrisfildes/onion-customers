using Microsoft.EntityFrameworkCore;
using OnionCustomers.Domain.Entities;
using OnionCustomers.Infrastructure.Repositories;
using OnionCustomers.Infrastructure.Tests.Shared;

namespace OnionCustomers.Infrastructure.Tests.Repositories;

public class CustomerRepositoryTests : BaseDbContextTests
{
    private static readonly DateTime Now = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    [Fact]
    public async Task Add_WhenSaved_StoresCustomer()
    {
        new CustomerRepository(_dbContext).Add(Customer.Create("Ada Lovelace", "ada@example.com", Now));
        await _dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        var stored = await _dbContext.Customers.SingleAsync(TestContext.Current.CancellationToken);
        Assert.Equal("ada@example.com", stored.Email);
    }

    [Fact]
    public async Task EmailExistsAsync_WhenCustomerHasEmail_ReturnsTrue()
    {
        _dbContext.Customers.Add(Customer.Create("Ada Lovelace", "ada@example.com", Now));
        await _dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        Assert.True(await new CustomerRepository(_dbContext)
            .EmailExistsAsync("ada@example.com", TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task EmailExistsAsync_WhenNoCustomerHasEmail_ReturnsFalse()
    {
        Assert.False(await new CustomerRepository(_dbContext)
            .EmailExistsAsync("ada@example.com", TestContext.Current.CancellationToken));
    }
}
