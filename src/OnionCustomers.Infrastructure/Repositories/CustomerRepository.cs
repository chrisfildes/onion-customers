using Microsoft.EntityFrameworkCore;
using OnionCustomers.Domain.Entities;
using OnionCustomers.Domain.Repositories;
using OnionCustomers.Infrastructure.Persistence;

namespace OnionCustomers.Infrastructure.Repositories;

internal sealed class CustomerRepository(AppDbContext dbContext) : ICustomerRepository
{
    public Task<Customer?> GetByIdAsync(long customerId, CancellationToken cancellationToken) =>
        dbContext.Customers.SingleOrDefaultAsync(c => c.Id == customerId, cancellationToken);

    public async Task<(IReadOnlyList<Customer> Items, int TotalCount)> SearchAsync(
        string? term, int pageIndex, int pageSize, CancellationToken cancellationToken)
    {
        var customers = dbContext.Customers.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(term))
            customers = customers.Where(c => c.Name.Contains(term) || c.Email.Contains(term));

        var totalCount = await customers.CountAsync(cancellationToken);

        var items = await customers
            .OrderBy(c => c.Name)
            .ThenBy(c => c.Id)
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken) =>
        dbContext.Customers.AnyAsync(c => c.Email == email, cancellationToken);

    public Task<bool> EmailExistsForAnotherCustomerAsync(string email, long customerId, CancellationToken cancellationToken) =>
        dbContext.Customers.AnyAsync(c => c.Email == email && c.Id != customerId, cancellationToken);

    public void Add(Customer customer) => dbContext.Customers.Add(customer);

    public void Remove(Customer customer) => dbContext.Customers.Remove(customer);
}
