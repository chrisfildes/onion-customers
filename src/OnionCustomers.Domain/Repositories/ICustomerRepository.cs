using OnionCustomers.Domain.Entities;

namespace OnionCustomers.Domain.Repositories;

public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(long customerId, CancellationToken cancellationToken);

    Task<(IReadOnlyList<Customer> Items, int TotalCount)> SearchAsync(
        string? term, int pageIndex, int pageSize, CancellationToken cancellationToken);

    Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken);

    Task<bool> EmailExistsForAnotherCustomerAsync(string email, long customerId, CancellationToken cancellationToken);

    void Add(Customer customer);

    void Remove(Customer customer);
}
