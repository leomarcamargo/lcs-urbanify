using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Rotamo.Application.Core.Behaviors;
using Rotamo.Rides.Application.Locking;
using Rotamo.Rides.Application.Services;
using Rotamo.Rides.Application.Services.Abstractions;

namespace Rotamo.Rides.Application.Extensions;

/// <summary>Registration of the Rides use cases.</summary>
public static class RidesApplicationExtensions
{
    /// <summary>Adds the mediator, its handlers, the validation step, the validators and the start locks.</summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddRidesApplication(this IServiceCollection services)
    {
        services.AddMediator(options =>
        {
            // Scoped, because the handlers depend on the scoped DbContext. The library default is Singleton.
            options.ServiceLifetime = ServiceLifetime.Scoped;
            options.PipelineBehaviors = [typeof(ValidationBehavior<,>)];
        });
        services.AddValidatorsFromAssemblyContaining(typeof(RidesApplicationExtensions));
        services.AddSingleton<ILockReleaseService, LockReleaseService>();
        services.AddSingleton<RideStartLock>();
        services.AddScoped<IVehicleReleaseService, VehicleReleaseService>();

        return services;
    }
}
