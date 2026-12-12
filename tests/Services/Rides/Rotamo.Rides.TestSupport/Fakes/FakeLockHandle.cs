using Medallion.Threading;

namespace Rotamo.Rides.TestSupport.Fakes;

/// <summary>A held lock that records its release and can be told that it was lost.</summary>
/// <param name="name">The name of the lock.</param>
/// <param name="events">The shared log of what happened, in order.</param>
public sealed class FakeLockHandle(
    string name,
    List<string> events) : IDistributedSynchronizationHandle
{
    private readonly CancellationTokenSource _lostSource = new();

    public CancellationToken HandleLostToken => _lostSource.Token;

    /// <summary>Gets or sets whether releasing the lock fails, as when Redis is unreachable.</summary>
    public bool ThrowOnRelease { get; set; }

    public void Lose() => _lostSource.Cancel();

    public void Dispose()
    {
        events.Add($"release {name}");
        if (ThrowOnRelease)
            throw new InvalidOperationException("The lock service is unreachable.");
    }

    public ValueTask DisposeAsync()
    {
        Dispose();
        return ValueTask.CompletedTask;
    }
}
