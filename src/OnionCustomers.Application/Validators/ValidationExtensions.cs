using FluentValidation.Results;
using OnionCustomers.Domain.Common;

namespace OnionCustomers.Application.Validators;

public static class ValidationExtensions
{
    public static Error ToError(this ValidationResult result) =>
        Error.Validation(
            "Validation.Failed",
            string.Join(" ", result.Errors.Select(e => e.ErrorMessage)));
}
