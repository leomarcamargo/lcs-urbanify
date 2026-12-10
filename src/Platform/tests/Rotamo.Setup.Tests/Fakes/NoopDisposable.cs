namespace Rotamo.Setup.Tests.Fakes;

internal sealed class NoopDisposable : IAsyncDisposable
{
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;
}
