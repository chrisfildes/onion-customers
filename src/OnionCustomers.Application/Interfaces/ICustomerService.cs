using OnionCustomers.Application.DTOs;
using OnionCustomers.Domain.Common;

namespace OnionCustomers.Application.Interfaces;

public interface ICustomerService
{
    Task<Result<long>> CreateAsync(CreateCustomerRequest request, CancellationToken cancellationToken);

    Task<Result<CustomerResponse>> GetByIdAsync(long customerId, CancellationToken cancellationToken);

    Task<Result<PagedResponse<CustomerResponse>>> SearchAsync(SearchCustomersRequest request, CancellationToken cancellationToken);

    Task<Result> UpdateAsync(long customerId, UpdateCustomerRequest request, CancellationToken cancellationToken);

    Task<Result> DeleteAsync(long customerId, CancellationToken cancellationToken);
}
