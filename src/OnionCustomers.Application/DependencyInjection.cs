using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using OnionCustomers.Application.Interfaces;
using OnionCustomers.Application.Services;

namespace OnionCustomers.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        services.AddScoped<ICustomerService, CustomerService>();

        return services;
    }
}
