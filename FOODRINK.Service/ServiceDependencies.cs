using FOODRINK.Infrastructure.Interface;
using FOODRINK.Infrastructure.Repository;
using FOODRINK.Service.Implementation;
using Microsoft.Extensions.DependencyInjection;

namespace FOODRINK.Service;
public static class ServiceDependency
{
    public static IServiceCollection AddServiceDependencies(this IServiceCollection services)
    {
        services.AddTransient<ICustomerService, CustomerService>()
            .AddTransient<ICustomerRepository, CustomerRepository>()
            .AddTransient<IUserService, UserService>();

        return services;
    }
}
