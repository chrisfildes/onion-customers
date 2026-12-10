using Microsoft.EntityFrameworkCore;
using OnionCustomers.Domain.Entities;
using OnionCustomers.Infrastructure.Repositories;
using OnionCustomers.Infrastructure.Tests.Shared;

namespace OnionCustomers.Infrastructure.Tests.Repositories;

public class CustomerRepositoryTests : BaseDbContextTests
{
    private static readonly DateTime Now = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    private CustomerRepository CreateRepository() => new(_dbContext);

    private async Task<Customer> AddCustomerAsync(string name, string email)
    {
        var customer = Customer.Create(name, email, Now);
        _dbContext.Customers.Add(customer);
        await _dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);
        return customer;
    }

    [Fact]
    public async Task Add_WhenSaved_StoresCustomer()
    {
        CreateRepository().Add(Customer.Create("Ada Lovelace", "ada@example.com", Now));
        await _dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        var stored = await _dbContext.Customers.SingleAsync(TestContext.Current.CancellationToken);
        Assert.Equal("ada@example.com", stored.Email);
    }

    [Fact]
    public async Task Remove_WhenSaved_DeletesCustomer()
    {
        var customer = await AddCustomerAsync("Ada Lovelace", "ada@example.com");

        CreateRepository().Remove(customer);
        await _dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        Assert.False(await _dbContext.Customers.AnyAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task GetByIdAsync_WhenCustomerExists_ReturnsCustomer()
    {
        var customer = await AddCustomerAsync("Ada Lovelace", "ada@example.com");

        var found = await CreateRepository().GetByIdAsync(customer.Id, TestContext.Current.CancellationToken);

        Assert.Equal("ada@example.com", found?.Email);
    }

    [Fact]
    public async Task GetByIdAsync_WhenCustomerDoesNotExist_ReturnsNull()
    {
        Assert.Null(await CreateRepository().GetByIdAsync(99, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task SearchAsync_WhenNoTerm_ReturnsAllCustomersOrderedByName()
    {
        await AddCustomersAsync();

        var (items, totalCount) = await CreateRepository().SearchAsync(null, 0, 10, TestContext.Current.CancellationToken);

        Assert.Equal(["Ada Lovelace", "Alan Turing", "Grace Hopper"], items.Select(c => c.Name));
        Assert.Equal(3, totalCount);
    }

    [Fact]
    public async Task SearchAsync_WhenTermMatchesNameOrEmail_ReturnsMatches()
    {
        await AddCustomersAsync();

        var (items, _) = await CreateRepository().SearchAsync("example", 0, 10, TestContext.Current.CancellationToken);

        Assert.Equal(["Ada Lovelace", "Grace Hopper"], items.Select(c => c.Name));
    }

    [Fact]
    public async Task SearchAsync_WhenPageSizeIsSmallerThanCount_ReturnsRequestedPage()
    {
        await AddCustomersAsync();

        var (items, totalCount) = await CreateRepository().SearchAsync(null, 1, 2, TestContext.Current.CancellationToken);

        Assert.Equal(["Grace Hopper"], items.Select(c => c.Name));
        Assert.Equal(3, totalCount);
    }

    [Fact]
    public async Task EmailExistsAsync_WhenCustomerHasEmail_ReturnsTrue()
    {
        await AddCustomerAsync("Ada Lovelace", "ada@example.com");

        Assert.True(await CreateRepository().EmailExistsAsync("ada@example.com", TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task EmailExistsAsync_WhenNoCustomerHasEmail_ReturnsFalse()
    {
        Assert.False(await CreateRepository().EmailExistsAsync("ada@example.com", TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task EmailExistsForAnotherCustomerAsync_WhenAnotherCustomerHasEmail_ReturnsTrue()
    {
        var ada = await AddCustomerAsync("Ada Lovelace", "ada@example.com");
        await AddCustomerAsync("Grace Hopper", "grace@example.com");

        Assert.True(await CreateRepository()
            .EmailExistsForAnotherCustomerAsync("grace@example.com", ada.Id, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task EmailExistsForAnotherCustomerAsync_WhenOnlyThisCustomerHasEmail_ReturnsFalse()
    {
        var ada = await AddCustomerAsync("Ada Lovelace", "ada@example.com");

        Assert.False(await CreateRepository()
            .EmailExistsForAnotherCustomerAsync("ada@example.com", ada.Id, TestContext.Current.CancellationToken));
    }

    private async Task AddCustomersAsync()
    {
        await AddCustomerAsync("Grace Hopper", "grace@example.com");
        await AddCustomerAsync("Ada Lovelace", "ada@example.com");
        await AddCustomerAsync("Alan Turing", "alan@sample.org");
    }
}
