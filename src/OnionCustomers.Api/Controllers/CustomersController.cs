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
            ? CreatedAtAction(nameof(Get), new { customerId = result.Value }, new { id = result.Value })
            : this.Problem(result.Error);
    }

    /// <summary>Returns a single customer for the specified CustomerId.</summary>
    [HttpGet("{customerId:long}")]
    [ProducesResponseType<CustomerResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(long customerId, CancellationToken cancellationToken)
    {
        var result = await customerService.GetByIdAsync(customerId, cancellationToken);

        return result.IsSuccess
            ? Ok(result.Value)
            : this.Problem(result.Error);
    }

    /// <summary>Returns a zero-based page of customers ordered by name. The optional term matches part of the name or email.</summary>
    [HttpGet]
    [ProducesResponseType<PagedResponse<CustomerResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Search([FromQuery] SearchCustomersRequest request, CancellationToken cancellationToken)
    {
        var result = await customerService.SearchAsync(request, cancellationToken);

        return result.IsSuccess
            ? Ok(result.Value)
            : this.Problem(result.Error);
    }

    /// <summary>Changes a customer's name and email. The email must not belong to another customer.</summary>
    [HttpPut("{customerId:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(long customerId, UpdateCustomerRequest request, CancellationToken cancellationToken)
    {
        var result = await customerService.UpdateAsync(customerId, request, cancellationToken);

        return result.IsSuccess
            ? NoContent()
            : this.Problem(result.Error);
    }

    /// <summary>Deletes a customer by CustomerId.</summary>
    [HttpDelete("{customerId:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(long customerId, CancellationToken cancellationToken)
    {
        var result = await customerService.DeleteAsync(customerId, cancellationToken);

        return result.IsSuccess
            ? NoContent()
            : this.Problem(result.Error);
    }
}
