using OnionCustomers.Domain.Entities;

namespace OnionCustomers.Domain.Repositories;

public interface ICustomerRepository
{
    Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken);

    void Add(Customer customer);
}
