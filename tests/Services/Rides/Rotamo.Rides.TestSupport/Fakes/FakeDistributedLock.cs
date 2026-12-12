using Medallion.Threading;

namespace Rotamo.Rides.TestSupport.Fakes;

/// <summary>A lock that is either free or held by someone else, and records every attempt.</summary>
/// <param name="name">The name of the lock.</param>
/// <param name="isHeldByOther">Whether another holder already has the lock.</param>
/// <param name="events">The shared log of what happened, in order.</param>
/// <param name="handles">Where the handles given out are kept.</param>
/// <param name="loseOnAcquire">Whether the handle given out already reports its lock as lost.</param>
/// <param name="throwOnRelease">Whether the handle given out fails when it is released.</param>
/// <param name="failOnAcquire">Whether the lock store fails when the lock is asked for, as a Redis outage does.</param>
public sealed class FakeDistributedLock(
    string name,
    bool isHeldByOther,
    List<string> events,
    List<FakeLockHandle> handles,
    bool loseOnAcquire,
    bool throwOnRelease,
    bool failOnAcquire) : IDistributedLock
{
    public string Name => name;

    public IDistributedSynchronizationHandle? TryAcquire(
        TimeSpan timeout = default,
        CancellationToken cancellationToken = default)
    {
        events.Add($"try {name}");
        if (failOnAcquire)
            throw new InvalidOperationException("The lock store is down");

        if (isHeldByOther)
            return null;

        var handle = new FakeLockHandle(name, events) { ThrowOnRelease = throwOnRelease };
        handles.Add(handle);
        if (loseOnAcquire)
            handle.Lose();

        return handle;
    }

    public IDistributedSynchronizationHandle Acquire(
        TimeSpan? timeout = null,
        CancellationToken cancellationToken = default) =>
        TryAcquire(timeout ?? default, cancellationToken) ?? throw new TimeoutException();

    public ValueTask<IDistributedSynchronizationHandle?> TryAcquireAsync(
        TimeSpan timeout = default,
        CancellationToken cancellationToken = default) =>
        ValueTask.FromResult(TryAcquire(timeout, cancellationToken));

    public ValueTask<IDistributedSynchronizationHandle> AcquireAsync(
        TimeSpan? timeout = null,
        CancellationToken cancellationToken = default) =>
        ValueTask.FromResult(Acquire(timeout, cancellationToken));
}
