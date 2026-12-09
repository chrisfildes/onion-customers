using Microsoft.AspNetCore.Mvc;
using OnionCustomers.Api.Common;
using OnionCustomers.Application.DTOs;
using OnionCustomers.Application.Interfaces;

namespace OnionCustomers.Api.Controllers;

[ApiController]
[Route("customers")]
public sealed class CustomersController(ICustomerService customerService) : ControllerBase
{
    /// <summary>Creates a customer. The email must be unique.</summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(CreateCustomerRequest request, CancellationToken cancellationToken)
    {
        var result = await customerService.CreateAsync(request, cancellationToken);

        return result.IsSuccess
            ? Created($"/customers/{result.Value}", new { id = result.Value })
            : this.Problem(result.Error);
    }
}
