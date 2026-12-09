using Microsoft.AspNetCore.Mvc;
using OnionCustomers.Domain.Common;

namespace OnionCustomers.Api.Common;

public static class ErrorResults
{
    public static ObjectResult Problem(this ControllerBase controller, Error error) =>
        controller.Problem(
            title: error.Code,
            detail: error.Description,
            statusCode: error.Type switch
            {
                ErrorType.Validation => StatusCodes.Status400BadRequest,
                ErrorType.NotFound => StatusCodes.Status404NotFound,
                ErrorType.Conflict => StatusCodes.Status409Conflict,
                _ => StatusCodes.Status500InternalServerError
            });
}
