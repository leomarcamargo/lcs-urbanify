using Rotamo.Setup.Abstractions;


namespace Rotamo.Setup.Tests.Fakes;

internal sealed class FakeStep(
    string name,
    List<string> calls,
    bool fail = false) : ISetupStep
{
    public string Name => name;

    public Task RunAsync(CancellationToken cancellationToken)
    {
        calls.Add(name);
        return fail ? Task.FromException(new InvalidOperationException("boom")) : Task.CompletedTask;
    }
}
