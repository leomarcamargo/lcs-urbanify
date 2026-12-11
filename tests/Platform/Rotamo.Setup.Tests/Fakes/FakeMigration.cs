using Rotamo.Setup.Abstractions;


namespace Rotamo.Setup.Tests.Fakes;

internal sealed class FakeMigration(string service) : IServiceMigration
{
    public string Service => service;

    public bool Applied { get; private set; }

    public Task MigrateAsync(CancellationToken cancellationToken)
    {
        Applied = true;
        return Task.CompletedTask;
    }
}
