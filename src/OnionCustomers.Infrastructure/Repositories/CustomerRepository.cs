using Microsoft.EntityFrameworkCore;
using OnionCustomers.Domain.Entities;
using OnionCustomers.Domain.Repositories;
using OnionCustomers.Infrastructure.Persistence;

namespace OnionCustomers.Infrastructure.Repositories;

internal sealed class CustomerRepository(AppDbContext dbContext) : ICustomerRepository
{
    public Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken) =>
        dbContext.Customers.AnyAsync(c => c.Email == email, cancellationToken);

    public void Add(Customer customer) => dbContext.Customers.Add(customer);
}
