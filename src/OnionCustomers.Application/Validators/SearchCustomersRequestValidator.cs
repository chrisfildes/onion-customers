using FluentValidation;
using OnionCustomers.Application.DTOs;

namespace OnionCustomers.Application.Validators;

public sealed class SearchCustomersRequestValidator : AbstractValidator<SearchCustomersRequest>
{
    public const int TermMaxLength = 100;

    public const int MaxPageSize = 100;

    public SearchCustomersRequestValidator()
    {
        RuleFor(q => q.Term)
            .MaximumLength(TermMaxLength);

        RuleFor(q => q.PageIndex)
            .GreaterThanOrEqualTo(0)
            .LessThanOrEqualTo(q => int.MaxValue / Math.Max(q.PageSize, 1))
            .WithMessage("'{PropertyName}' is too large for the page size.");

        RuleFor(q => q.PageSize)
            .InclusiveBetween(1, MaxPageSize);
    }
}
