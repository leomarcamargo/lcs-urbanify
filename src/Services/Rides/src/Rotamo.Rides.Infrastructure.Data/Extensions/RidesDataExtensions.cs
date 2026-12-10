using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Rotamo.Infrastructure.Persistence.Extensions;
using Rotamo.Rides.Domain.Abstractions;
using Rotamo.Rides.Infrastructure.Data.Contexts;
using Rotamo.Rides.Infrastructure.Data.Repositories;

namespace Rotamo.Rides.Infrastructure.Data.Extensions;

/// <summary>Registration of the Rides persistence.</summary>
public static class RidesDataExtensions
{
    /// <summary>The connection string name of the Rides database.</summary>
    public const string ConnectionStringName = "rides-db";

    /// <summary>Adds the database context and the repositories.</summary>
    /// <param name="builder">The application builder.</param>
    /// <returns>The same builder, for chaining.</returns>
    public static IHostApplicationBuilder AddRidesData(this IHostApplicationBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.AddServiceDbContext<RidesDbContext>(ConnectionStringName);
        builder.Services.AddScoped<IRideRepository, RideRepository>();

        return builder;
    }
}
