using FluentValidation;
using OnionCustomers.Application.DTOs;
using OnionCustomers.Domain.Entities;

namespace OnionCustomers.Application.Validators;

public sealed class UpdateCustomerRequestValidator : AbstractValidator<UpdateCustomerRequest>
{
    public UpdateCustomerRequestValidator()
    {
        RuleFor(c => c.Name)
            .NotEmpty()
            .MaximumLength(Customer.NameMaxLength);

        RuleFor(c => c.Email)
            .NotEmpty()
            .MaximumLength(Customer.EmailMaxLength)
            .EmailAddress();
    }
}
