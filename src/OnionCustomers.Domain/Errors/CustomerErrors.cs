using OnionCustomers.Domain.Common;
using OnionCustomers.Domain.Entities;

namespace OnionCustomers.Domain.Errors;

public static class CustomerErrors
{
    public static Error NotFound(long customerId) =>
        Error.NotFound($"Customers.{nameof(Customer)}{nameof(NotFound)}", $"Customer '{customerId}' was not found");

    public static Error EmailAlreadyExists(string email) =>
        Error.Conflict($"Customers.{nameof(Customer)}{nameof(EmailAlreadyExists)}", $"A customer with email '{email}' already exists");
}
