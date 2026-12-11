using Rotamo.Setup.Abstractions;
using Rotamo.Setup.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Rotamo.Setup.Migrations;

/// <summary>Applies the migrations of the services that are part of the active profile and skips the others.</summary>
/// <param name="serviceMigrations">The migrations registered by the services.</param>
/// <param name="setupOptions">The Setup settings, with the active services.</param>
/// <param name="logger">The logger.</param>
internal sealed partial class MigrationStep(
    IEnumerable<IServiceMigration> serviceMigrations,
    IOptions<SetupOptions> setupOptions,
    ILogger<MigrationStep> logger) : ISetupStep
{
    /// <inheritdoc />
    public string Name => "Service migrations";

    /// <inheritdoc />
    public async Task RunAsync(CancellationToken cancellationToken)
    {
        var active = setupOptions.Value.ActiveServices.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var applied = 0;

        foreach (var serviceMigration in serviceMigrations)
        {
            if (!active.Contains(serviceMigration.Service))
            {
                LogSkipped(logger, serviceMigration.Service);
                continue;
            }

            await serviceMigration.MigrateAsync(cancellationToken);
            applied++;
            LogApplied(logger, serviceMigration.Service);
        }

        if (applied == 0)
            LogNothingToApply(logger);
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
