using FluentValidation;
using OnionCustomers.Application.DTOs;
using OnionCustomers.Domain.Entities;

namespace OnionCustomers.Application.Validators;

public sealed class CreateCustomerRequestValidator : AbstractValidator<CreateCustomerRequest>
{
    public CreateCustomerRequestValidator()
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
