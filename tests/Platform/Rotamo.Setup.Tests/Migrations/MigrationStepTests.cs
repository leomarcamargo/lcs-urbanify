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
        var fleet = new FakeMigration("fleet");
        var billing = new FakeMigration("billing");
        var step = Create([fleet, billing], "Fleet");

        await step.RunAsync(TestContext.Current.CancellationToken);

        fleet.Applied.ShouldBeTrue();
        billing.Applied.ShouldBeFalse();
    }

    [Fact]
    public async Task RunAsync_WhenNoMigrationIsRegistered_ShouldComplete()
    {
        var step = Create([], "fleet");

        await Should.NotThrowAsync(() => step.RunAsync(TestContext.Current.CancellationToken));
    }

    private static MigrationStep Create(
        IEnumerable<IServiceMigration> migrations,
        params string[] active) =>
        new(migrations, Microsoft.Extensions.Options.Options.Create(new SetupOptions { ActiveServices = active }), NullLogger<MigrationStep>.Instance);
}
