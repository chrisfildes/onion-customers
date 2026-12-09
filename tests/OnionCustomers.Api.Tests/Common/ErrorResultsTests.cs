using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnionCustomers.Api.Common;
using OnionCustomers.Api.Tests.Shared;
using OnionCustomers.Domain.Common;

namespace OnionCustomers.Api.Tests.Common;

public class ErrorResultsTests
{
    private sealed class TestController : ControllerBase;

    [Theory]
    [InlineData(ErrorType.Validation, StatusCodes.Status400BadRequest)]
    [InlineData(ErrorType.NotFound, StatusCodes.Status404NotFound)]
    [InlineData(ErrorType.Conflict, StatusCodes.Status409Conflict)]
    [InlineData(ErrorType.Failure, StatusCodes.Status500InternalServerError)]
    public void Problem_WhenErrorHasType_ReturnsMatchingStatus(ErrorType type, int status)
    {
        var result = new TestController().WithHttpContext().Problem(new Error("Test.Code", "Test", type));

        Assert.Equal(status, result.StatusCode);
        Assert.Equal("Test.Code", Assert.IsType<ProblemDetails>(result.Value).Title);
    }
}
