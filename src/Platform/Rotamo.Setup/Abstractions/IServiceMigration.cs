using Rotamo.Setup.Catalogs;

namespace Rotamo.Setup.Abstractions;

/// <summary>Applies the database migrations of one service. Each service registers its own implementation.</summary>
public interface IServiceMigration
{
    /// <summary>Gets the lower-case name of the service, as in <see cref="ServiceCatalog.Services"/>.</summary>
    string Service { get; }

    /// <summary>Applies the pending migrations.</summary>
    /// <param name="cancellationToken">Cancels the migration.</param>
    /// <returns>A task that completes when the database is up to date.</returns>
    Task MigrateAsync(CancellationToken cancellationToken);
}
