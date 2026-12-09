using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace OnionCustomers.Api.Tests.Shared;

public static class ControllerTestContext
{
    // ControllerBase.Problem needs the MVC services, which a unit test does not have by default
    public static T WithHttpContext<T>(this T controller)
        where T : ControllerBase
    {
        var services = new ServiceCollection()
            .AddLogging()
            .AddMvcCore()
            .Services
            .BuildServiceProvider();

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { RequestServices = services }
        };

        return controller;
    }
}
