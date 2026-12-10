using Rotamo.Fleet.Application.Handlers;

namespace Rotamo.Fleet.API.Extensions;

/// <summary>Registration of the Fleet use cases.</summary>
internal static class FleetHandlerExtensions
{
    /// <summary>Adds one handler per use case.</summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddFleetHandlers(this IServiceCollection services) =>
        services
            .AddScoped<ListVehiclesHandler>()
            .AddScoped<GetVehicleHandler>()
            .AddScoped<CreateVehicleHandler>()
            .AddScoped<UpdateVehicleStatusHandler>();
}
