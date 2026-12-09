using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using OnionCustomers.Api.Controllers;
using OnionCustomers.Api.Tests.Shared;
using OnionCustomers.Application.DTOs;
using OnionCustomers.Application.Interfaces;
using OnionCustomers.Domain.Common;
using OnionCustomers.Domain.Errors;

namespace OnionCustomers.Api.Tests.Controllers;

public class CustomersControllerTests
{
    private readonly ICustomerService _customerService = Substitute.For<ICustomerService>();

    [Fact]
    public async Task Create_WhenServiceSucceeds_Returns201()
    {
        var request = new CreateCustomerRequest("Ada Lovelace", "ada@example.com");
        _customerService.CreateAsync(request, Arg.Any<CancellationToken>()).Returns(Result.Success(42L));

        var response = await new CustomersController(_customerService).WithHttpContext()
            .Create(request, TestContext.Current.CancellationToken);

        var created = Assert.IsType<CreatedResult>(response);
        Assert.Equal(StatusCodes.Status201Created, created.StatusCode);
    }

    [Fact]
    public async Task Create_WhenEmailAlreadyExists_Returns409()
    {
        var request = new CreateCustomerRequest("Ada Lovelace", "ada@example.com");
        _customerService.CreateAsync(request, Arg.Any<CancellationToken>())
            .Returns(Result.Failure<long>(CustomerErrors.EmailAlreadyExists("ada@example.com")));

        var response = await new CustomersController(_customerService).WithHttpContext()
            .Create(request, TestContext.Current.CancellationToken);

        var problem = Assert.IsType<ObjectResult>(response);
        Assert.Equal(StatusCodes.Status409Conflict, problem.StatusCode);
    }
}
