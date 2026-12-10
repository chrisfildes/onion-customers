using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OnionCustomers.Domain.Common;
using OnionCustomers.Domain.Repositories;
using OnionCustomers.Infrastructure.Persistence;
using OnionCustomers.Infrastructure.Repositories;
using OnionCustomers.Infrastructure.Time;

namespace OnionCustomers.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString(AppDbContext.ConnectionStringName)));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddSingleton<IClock, SystemClock>();

        services.AddScoped<ICustomerRepository, CustomerRepository>();

        return services;
    }
}
