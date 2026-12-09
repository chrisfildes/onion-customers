using OnionCustomers.Application.DTOs;
using OnionCustomers.Domain.Common;

namespace OnionCustomers.Application.Interfaces;

public interface ICustomerService
{
    Task<Result<long>> CreateAsync(CreateCustomerRequest request, CancellationToken cancellationToken);
}
