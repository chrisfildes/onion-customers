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

    private CustomersController CreateController() => new CustomersController(_customerService).WithHttpContext();

    // ---- Create

    [Fact]
    public async Task Create_WhenServiceSucceeds_Returns201()
    {
        var request = new CreateCustomerRequest("Ada Lovelace", "ada@example.com");
        _customerService.CreateAsync(request, Arg.Any<CancellationToken>()).Returns(Result.Success(42L));

        var response = await CreateController().Create(request, TestContext.Current.CancellationToken);

        var created = Assert.IsType<CreatedAtActionResult>(response);
        Assert.Equal(nameof(CustomersController.Get), created.ActionName);
        Assert.Equal(42L, created.RouteValues?["customerId"]);
    }

    [Fact]
    public async Task Create_WhenEmailAlreadyExists_Returns409()
    {
        var request = new CreateCustomerRequest("Ada Lovelace", "ada@example.com");
        _customerService.CreateAsync(request, Arg.Any<CancellationToken>())
            .Returns(Result.Failure<long>(CustomerErrors.EmailAlreadyExists("ada@example.com")));

        var response = await CreateController().Create(request, TestContext.Current.CancellationToken);

        Assert.Equal(StatusCodes.Status409Conflict, Assert.IsType<ObjectResult>(response).StatusCode);
    }

    // ---- Get

    [Fact]
    public async Task Get_WhenCustomerExists_Returns200()
    {
        var customer = new CustomerResponse(7, "Ada Lovelace", "ada@example.com", DateTime.UtcNow, DateTime.UtcNow);
        _customerService.GetByIdAsync(7, Arg.Any<CancellationToken>()).Returns(Result.Success(customer));

        var response = await CreateController().Get(7, TestContext.Current.CancellationToken);

        Assert.Equal(customer, Assert.IsType<OkObjectResult>(response).Value);
    }

    [Fact]
    public async Task Get_WhenCustomerDoesNotExist_Returns404()
    {
        _customerService.GetByIdAsync(7, Arg.Any<CancellationToken>())
            .Returns(Result.Failure<CustomerResponse>(CustomerErrors.NotFound(7)));

        var response = await CreateController().Get(7, TestContext.Current.CancellationToken);

        Assert.Equal(StatusCodes.Status404NotFound, Assert.IsType<ObjectResult>(response).StatusCode);
    }

    // ---- Search

    [Fact]
    public async Task Search_WhenServiceSucceeds_Returns200()
    {
        var request = new SearchCustomersRequest("ada");
        var page = new PagedResponse<CustomerResponse>([], 0, 10, 0, 0);
        _customerService.SearchAsync(request, Arg.Any<CancellationToken>()).Returns(Result.Success(page));

        var response = await CreateController().Search(request, TestContext.Current.CancellationToken);

        Assert.Equal(page, Assert.IsType<OkObjectResult>(response).Value);
    }

    [Fact]
    public async Task Search_WhenRequestIsInvalid_Returns400()
    {
        var request = new SearchCustomersRequest(PageSize: 0);
        _customerService.SearchAsync(request, Arg.Any<CancellationToken>())
            .Returns(Result.Failure<PagedResponse<CustomerResponse>>(Error.Validation("Validation.Failed", "Bad page size")));

        var response = await CreateController().Search(request, TestContext.Current.CancellationToken);

        Assert.Equal(StatusCodes.Status400BadRequest, Assert.IsType<ObjectResult>(response).StatusCode);
    }

    // ---- Update

    [Fact]
    public async Task Update_WhenServiceSucceeds_Returns204()
    {
        var request = new UpdateCustomerRequest("Ada King", "ada.king@example.com");
        _customerService.UpdateAsync(7, request, Arg.Any<CancellationToken>()).Returns(Result.Success());

        var response = await CreateController().Update(7, request, TestContext.Current.CancellationToken);

        Assert.IsType<NoContentResult>(response);
    }

    [Fact]
    public async Task Update_WhenCustomerDoesNotExist_Returns404()
    {
        var request = new UpdateCustomerRequest("Ada King", "ada.king@example.com");
        _customerService.UpdateAsync(7, request, Arg.Any<CancellationToken>()).Returns(Result.Failure(CustomerErrors.NotFound(7)));

        var response = await CreateController().Update(7, request, TestContext.Current.CancellationToken);

        Assert.Equal(StatusCodes.Status404NotFound, Assert.IsType<ObjectResult>(response).StatusCode);
    }

    [Fact]
    public async Task Update_WhenEmailBelongsToAnotherCustomer_Returns409()
    {
        var request = new UpdateCustomerRequest("Ada King", "grace@example.com");
        _customerService.UpdateAsync(7, request, Arg.Any<CancellationToken>())
            .Returns(Result.Failure(CustomerErrors.EmailAlreadyExists("grace@example.com")));

        var response = await CreateController().Update(7, request, TestContext.Current.CancellationToken);

        Assert.Equal(StatusCodes.Status409Conflict, Assert.IsType<ObjectResult>(response).StatusCode);
    }

    // ---- Delete

    [Fact]
    public async Task Delete_WhenServiceSucceeds_Returns204()
    {
        _customerService.DeleteAsync(7, Arg.Any<CancellationToken>()).Returns(Result.Success());

        var response = await CreateController().Delete(7, TestContext.Current.CancellationToken);

        Assert.IsType<NoContentResult>(response);
    }

    [Fact]
    public async Task Delete_WhenCustomerDoesNotExist_Returns404()
    {
        _customerService.DeleteAsync(7, Arg.Any<CancellationToken>()).Returns(Result.Failure(CustomerErrors.NotFound(7)));

        var response = await CreateController().Delete(7, TestContext.Current.CancellationToken);

        Assert.Equal(StatusCodes.Status404NotFound, Assert.IsType<ObjectResult>(response).StatusCode);
    }
}
