using FluentValidation;
using FOODRINK.Core.Behaviors;
using FOODRINK.Core.Mapping;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace FOODRINK.Core;
public static class CoreDependencies
{
    public static IServiceCollection AddCoreDependencies(this IServiceCollection services)
    {
        // Mediator
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CoreDependencies).Assembly));

        // AutoMapper
        services.AddAutoMapper(typeof(CoreDependencies).Assembly);

        // FluentValidation
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        // Mapster
        MapsterConfig.Configure(services);

        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        return services;
    }
}
