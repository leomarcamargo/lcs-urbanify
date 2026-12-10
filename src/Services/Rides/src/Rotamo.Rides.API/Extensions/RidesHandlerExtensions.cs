using Rotamo.Rides.Application.Handlers;

namespace Rotamo.Rides.API.Extensions;

/// <summary>Registration of the Rides use cases.</summary>
internal static class RidesHandlerExtensions
{
    /// <summary>Adds one handler per use case.</summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddRidesHandlers(this IServiceCollection services) =>
        services
            .AddScoped<ListRidesHandler>()
            .AddScoped<ListVehicleRidesHandler>()
            .AddScoped<GetRideHandler>()
            .AddScoped<StartRideHandler>()
            .AddScoped<FinishRideHandler>()
            .AddScoped<CancelRideHandler>();
}
