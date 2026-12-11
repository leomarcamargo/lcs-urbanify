using Microsoft.EntityFrameworkCore;
using Rotamo.Setup.Abstractions;

namespace Rotamo.Setup.Migrations;

/// <summary>Applies the EF Core migrations of one service database.</summary>
/// <typeparam name="TContext">The database context of the service.</typeparam>
/// <param name="service">The service name.</param>
/// <param name="createDbContext">Creates a context connected to the service database.</param>
internal sealed class DbContextServiceMigration<TContext>(
    string service,
    Func<TContext> createDbContext) : IServiceMigration
    where TContext : DbContext
{
    /// <inheritdoc />
    public string Service => service;

    /// <inheritdoc />
    public async Task MigrateAsync(CancellationToken cancellationToken)
    {
        await using var dbContext = createDbContext();
        await dbContext.Database.MigrateAsync(cancellationToken);
    }
}
