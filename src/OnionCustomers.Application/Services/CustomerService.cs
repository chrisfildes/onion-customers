using FluentValidation;
using OnionCustomers.Application.DTOs;
using OnionCustomers.Application.Interfaces;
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
    IValidator<CreateCustomerRequest> validator)
    : ICustomerService
{
    public async Task<Result<long>> CreateAsync(CreateCustomerRequest request, CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(request, cancellationToken);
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
}
