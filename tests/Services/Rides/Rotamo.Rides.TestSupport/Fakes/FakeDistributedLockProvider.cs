using Medallion.Threading;

namespace Rotamo.Rides.TestSupport.Fakes;

/// <summary>Hands out in-memory locks, so the order and the release of the locks can be asserted.</summary>
public sealed class FakeDistributedLockProvider : IDistributedLockProvider
{
    private readonly HashSet<string> _heldByOthers = [];
    private readonly HashSet<string> _failing = [];

    /// <summary>Gets what happened, in order: <c>try name</c> and <c>release name</c>.</summary>
    public List<string> Events { get; } = [];

    /// <summary>Gets the handles given out, in order.</summary>
    public List<FakeLockHandle> Handles { get; } = [];

    /// <summary>Gets or sets whether every handle given out already reports its lock as lost.</summary>
    public bool LoseOnAcquire { get; set; }

    /// <summary>Gets or sets whether every handle given out fails when it is released.</summary>
    public bool ThrowOnRelease { get; set; }

    /// <summary>Makes a lock look held by another holder.</summary>
    /// <param name="name">The name of the lock.</param>
    public void HoldByOther(string name) => _heldByOthers.Add(name);

    /// <summary>Makes the store fail when this lock is asked for.</summary>
    /// <param name="name">The name of the lock.</param>
    public void FailOn(string name) => _failing.Add(name);

    public IDistributedLock CreateLock(string name) =>
        new FakeDistributedLock(name, _heldByOthers.Contains(name), Events, Handles, LoseOnAcquire, ThrowOnRelease, _failing.Contains(name));
}
