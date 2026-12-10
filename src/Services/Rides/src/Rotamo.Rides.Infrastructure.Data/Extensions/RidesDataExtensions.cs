using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Rotamo.Infrastructure.Persistence.Interceptors;
using Rotamo.Rides.Domain.Abstractions;
using Rotamo.Rides.Infrastructure.Data.Contexts;
using Rotamo.Rides.Infrastructure.Data.Repositories;

namespace Rotamo.Rides.Infrastructure.Data.Extensions;

/// <summary>Registration of the Rides persistence.</summary>
public static class RidesDataExtensions
{
    /// <summary>The connection string name of the Rides database.</summary>
    public const string ConnectionStringName = "rides-db";

    /// <summary>Adds the database context, with auditing, health check and telemetry, and the repositories.</summary>
    /// <param name="builder">The application builder.</param>
    /// <returns>The same builder, for chaining.</returns>
    public static IHostApplicationBuilder AddRidesData(this IHostApplicationBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.Services.TryAddSingleton(TimeProvider.System);
        builder.Services.AddSingleton<AuditSaveChangesInterceptor>();
        builder.Services.AddDbContext<RidesDbContext>((services, options) => options
            .UseSqlServer(services.GetRequiredService<IConfiguration>().GetConnectionString(ConnectionStringName))
            .AddInterceptors(services.GetRequiredService<AuditSaveChangesInterceptor>()));
        builder.EnrichSqlServerDbContext<RidesDbContext>();

        builder.Services.AddScoped<IRideRepository, RideRepository>();

        return builder;
    }
}
