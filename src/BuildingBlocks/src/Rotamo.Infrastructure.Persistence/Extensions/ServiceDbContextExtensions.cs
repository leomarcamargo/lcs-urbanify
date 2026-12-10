using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Rotamo.Infrastructure.Persistence.Interceptors;

namespace Rotamo.Infrastructure.Persistence.Extensions;

/// <summary>Registration of the database context of a service.</summary>
public static class ServiceDbContextExtensions
{
    /// <summary>Adds a SQL Server context with auditing, health check, retries and telemetry.</summary>
    /// <typeparam name="TContext">The database context of the service.</typeparam>
    /// <param name="builder">The application builder.</param>
    /// <param name="connectionStringName">The name of its connection string.</param>
    /// <returns>The same builder, for chaining.</returns>
    public static IHostApplicationBuilder AddServiceDbContext<TContext>(
        this IHostApplicationBuilder builder,
        string connectionStringName)
        where TContext : DbContext
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.Services.TryAddSingleton(TimeProvider.System);
        builder.Services.TryAddSingleton<AuditSaveChangesInterceptor>();
        builder.Services.AddDbContext<TContext>((services, options) => options
            .UseSqlServer(services.GetRequiredService<IConfiguration>().GetConnectionString(connectionStringName))
            .AddInterceptors(services.GetRequiredService<AuditSaveChangesInterceptor>()));
        builder.EnrichSqlServerDbContext<TContext>();

        return builder;
    }
}
