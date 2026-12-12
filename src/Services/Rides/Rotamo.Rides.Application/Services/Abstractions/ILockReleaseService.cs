using Medallion.Threading;

namespace Rotamo.Rides.Application.Services.Abstractions;

/// <summary>Releases distributed locks.</summary>
public interface ILockReleaseService
{
    /// <summary>
    /// Releases a lock without throwing. A failed release must not hide the outcome of the operation: the lock
    /// expires on its own, and the database holds the rule meanwhile.
    /// </summary>
    /// <param name="distributedSynchronizationHandle">The handle to release.</param>
    /// <returns>A task that completes when the release was attempted.</returns>
    ValueTask TryReleaseAsync(IDistributedSynchronizationHandle distributedSynchronizationHandle);
}
