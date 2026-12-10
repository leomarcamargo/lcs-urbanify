using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Rotamo.Fleet.Domain.Abstractions;
using Rotamo.Fleet.Infrastructure.Data.Contexts;
using Rotamo.Fleet.Infrastructure.Data.Repositories;
using Rotamo.Infrastructure.Persistence.Interceptors;

namespace Rotamo.Fleet.Infrastructure.Data.Extensions;

/// <summary>Registration of the Fleet persistence.</summary>
public static class FleetDataExtensions
{
    /// <summary>The connection string name of the Fleet database.</summary>
    public const string ConnectionStringName = "fleet-db";

    /// <summary>Adds the database context, with auditing, health check and telemetry, and the repositories.</summary>
    /// <param name="builder">The application builder.</param>
    /// <returns>The same builder, for chaining.</returns>
    public static IHostApplicationBuilder AddFleetData(this IHostApplicationBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.Services.TryAddSingleton(TimeProvider.System);
        builder.Services.AddSingleton<AuditSaveChangesInterceptor>();
        builder.Services.AddDbContext<FleetDbContext>((services, options) => options
            .UseSqlServer(services.GetRequiredService<IConfiguration>().GetConnectionString(ConnectionStringName))
            .AddInterceptors(services.GetRequiredService<AuditSaveChangesInterceptor>()));
        builder.EnrichSqlServerDbContext<FleetDbContext>();

        builder.Services.AddScoped<IVehicleRepository, VehicleRepository>();

        return builder;
    }
}
