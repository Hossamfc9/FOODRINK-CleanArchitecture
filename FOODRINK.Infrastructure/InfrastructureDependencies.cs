using Microsoft.Extensions.DependencyInjection;
using FOODRINK.Infrastructure.Interface;
using FOODRINK.Infrastructure.Repository;

namespace FOODRINK.Infrastructure;
public static class InfrastructureDependencies
{
    public static IServiceCollection AddInfrastructureDependencies(this IServiceCollection services)
    {
        services.AddTransient(typeof(IRepository<>), typeof(Repository<>))
                .AddTransient(typeof(IUserRepository), typeof(UserRepository));
        services.AddTransient<ICustomerRepository, CustomerRepository>();
        return services;
    }
}
