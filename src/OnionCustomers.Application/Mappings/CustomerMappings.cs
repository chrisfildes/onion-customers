using OnionCustomers.Application.DTOs;
using OnionCustomers.Domain.Entities;

namespace OnionCustomers.Application.Mappings;

public static class CustomerMappings
{
    public static CustomerResponse ToResponse(this Customer customer) =>
        new(customer.Id, customer.Name, customer.Email, customer.CreatedAtUtc, customer.UpdatedAtUtc);
}
