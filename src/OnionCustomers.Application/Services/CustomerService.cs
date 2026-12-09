using FluentValidation;
using OnionCustomers.Application.DTOs;
using OnionCustomers.Application.Interfaces;
using OnionCustomers.Application.Mappings;
using OnionCustomers.Application.Validators;
using OnionCustomers.Domain.Common;
using OnionCustomers.Domain.Entities;
using OnionCustomers.Domain.Errors;
using OnionCustomers.Domain.Repositories;

namespace OnionCustomers.Application.Services;

internal sealed class CustomerService(
    ICustomerRepository customerRepository,
    IUnitOfWork unitOfWork,
    IClock clock,
    IValidator<CreateCustomerRequest> createValidator,
    IValidator<SearchCustomersRequest> searchValidator)
    : ICustomerService
{
    public async Task<Result<long>> CreateAsync(CreateCustomerRequest request, CancellationToken cancellationToken)
    {
        var validation = await createValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result.Failure<long>(validation.ToError());

        if (await customerRepository.EmailExistsAsync(request.Email, cancellationToken))
            return Result.Failure<long>(CustomerErrors.EmailAlreadyExists(request.Email));

        var customer = Customer.Create(request.Name, request.Email, clock.UtcNow);

        customerRepository.Add(customer);

        var saved = await unitOfWork.SaveChangesAsync(cancellationToken);

        if (saved.IsFailure)
        {
            // The unique constraint catches a concurrent create
            return Result.Failure<long>(saved.Error == DatabaseErrors.DuplicateKey
                ? CustomerErrors.EmailAlreadyExists(request.Email)
                : saved.Error);
        }

        return Result.Success(customer.Id);
    }

    public async Task<Result<CustomerResponse>> GetByIdAsync(long customerId, CancellationToken cancellationToken)
    {
        var customer = await customerRepository.GetByIdAsync(customerId, cancellationToken);

        return customer is null
            ? Result.Failure<CustomerResponse>(CustomerErrors.NotFound(customerId))
            : Result.Success(customer.ToResponse());
    }

    public async Task<Result<PagedResponse<CustomerResponse>>> SearchAsync(
        SearchCustomersRequest request, CancellationToken cancellationToken)
    {
        var validation = await searchValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result.Failure<PagedResponse<CustomerResponse>>(validation.ToError());

        var (items, totalCount) = await customerRepository.SearchAsync(
            request.Term, request.PageIndex, request.PageSize, cancellationToken);

        var pageCount = (totalCount + request.PageSize - 1) / request.PageSize;

        return Result.Success(new PagedResponse<CustomerResponse>(
            items.Select(c => c.ToResponse()).ToList(),
            request.PageIndex,
            request.PageSize,
            totalCount,
            pageCount));
    }

    public async Task<Result> DeleteAsync(long customerId, CancellationToken cancellationToken)
    {
        var customer = await customerRepository.GetByIdAsync(customerId, cancellationToken);

        if (customer is null)
            return Result.Failure(CustomerErrors.NotFound(customerId));

        customerRepository.Remove(customer);

        return await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
