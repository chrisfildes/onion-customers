using OnionCustomers.Domain.Common;
using OnionCustomers.Domain.Entities;

namespace OnionCustomers.Domain.Errors;

public static class CustomerErrors
{
    public static Error EmailAlreadyExists(string email) =>
        Error.Conflict($"Customers.{nameof(Customer)}{nameof(EmailAlreadyExists)}", $"A customer with email '{email}' already exists");
}
