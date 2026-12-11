using Rotamo.Setup.Abstractions;
using Rotamo.Setup.Migrations;
using Rotamo.Setup.Options;
using Rotamo.Setup.Tests.Fakes;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Shouldly;

namespace Rotamo.Setup.Tests.Migrations;

public sealed class MigrationStepTests
{
    [Fact]
    public async Task RunAsync_ShouldApplyOnlyTheMigrationsOfActiveServices()
    {
        var fleetMigration = new FakeMigration("fleet");
        var billingMigration = new FakeMigration("billing");
        var migrationStep = Create([fleetMigration, billingMigration], "Fleet");

        await migrationStep.RunAsync(TestContext.Current.CancellationToken);

        fleetMigration.Applied.ShouldBeTrue();
        billingMigration.Applied.ShouldBeFalse();
    }

    [Fact]
    public async Task RunAsync_WhenNoMigrationIsRegistered_ShouldComplete()
    {
        var migrationStep = Create([], "fleet");

        await Should.NotThrowAsync(() => migrationStep.RunAsync(TestContext.Current.CancellationToken));
    }

    private static MigrationStep Create(
        IEnumerable<IServiceMigration> migrations,
        params string[] active) =>
        new(migrations, Microsoft.Extensions.Options.Options.Create(new SetupOptions { ActiveServices = active }), NullLogger<MigrationStep>.Instance);
}
