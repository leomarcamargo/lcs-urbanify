using Rotamo.Setup.Abstractions;
using Rotamo.Setup.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Rotamo.Setup.Migrations;

/// <summary>Applies the migrations of the services that are part of the active profile and skips the others.</summary>
/// <param name="migrations">The migrations registered by the services.</param>
/// <param name="options">The Setup settings, with the active services.</param>
/// <param name="logger">The logger.</param>
internal sealed partial class MigrationStep(
    IEnumerable<IServiceMigration> migrations,
    IOptions<SetupOptions> options,
    ILogger<MigrationStep> logger) : ISetupStep
{
    /// <inheritdoc />
    public string Name => "Service migrations";

    /// <inheritdoc />
    public async Task RunAsync(CancellationToken cancellationToken)
    {
        var active = options.Value.ActiveServices.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var applied = 0;

        foreach (var migration in migrations)
        {
            if (!active.Contains(migration.Service))
            {
                LogSkipped(logger, migration.Service);
                continue;
            }

            await migration.MigrateAsync(cancellationToken).ConfigureAwait(false);
            applied++;
            LogApplied(logger, migration.Service);
        }

        if (applied == 0)
        {
            LogNothingToApply(logger);
        }
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Migrations of {Service} applied.")]
    private static partial void LogApplied(
        ILogger logger,
        string service);

    [LoggerMessage(Level = LogLevel.Information, Message = "Migrations of {Service} skipped: not in the active profile.")]
    private static partial void LogSkipped(
        ILogger logger,
        string service);

    [LoggerMessage(Level = LogLevel.Information, Message = "No service migrations to apply.")]
    private static partial void LogNothingToApply(ILogger logger);
}
