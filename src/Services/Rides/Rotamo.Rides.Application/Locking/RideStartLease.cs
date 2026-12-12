using Medallion.Threading;
using Rotamo.Rides.Application.Services.Abstractions;

namespace Rotamo.Rides.Application.Locking;

/// <summary>
/// The vehicle and rider locks held by one ride start. Its <see cref="Token"/> is cancelled when the caller cancels
/// or when either lock is lost, so the operation stops instead of running without the guarantee.
/// </summary>
public sealed class RideStartLease : IAsyncDisposable
{
    private readonly IDistributedSynchronizationHandle _vehicleHandle;
    private readonly IDistributedSynchronizationHandle _riderHandle;
    private readonly ILockReleaseService _lockReleaseService;
    private readonly CancellationTokenSource _linkedSource;

    /// <summary>Creates a lease over two locks that are already held.</summary>
    /// <param name="vehicleHandle">The handle of the vehicle lock.</param>
    /// <param name="riderHandle">The handle of the rider lock.</param>
    /// <param name="lockReleaseService">Releases the locks without throwing.</param>
    /// <param name="cancellationToken">The token of the caller.</param>
    public RideStartLease(
        IDistributedSynchronizationHandle vehicleHandle,
        IDistributedSynchronizationHandle riderHandle,
        ILockReleaseService lockReleaseService,
        CancellationToken cancellationToken)
    {
        _vehicleHandle = vehicleHandle;
        _riderHandle = riderHandle;
        _lockReleaseService = lockReleaseService;
        _linkedSource = CancellationTokenSource.CreateLinkedTokenSource(
            cancellationToken,
            vehicleHandle.HandleLostToken,
            riderHandle.HandleLostToken);
    }

    /// <summary>Gets the token that the whole operation has to observe.</summary>
    public CancellationToken Token => _linkedSource.Token;

    /// <summary>Gets a value indicating whether one of the locks was lost while it was held.</summary>
    public bool IsLockLost =>
        _vehicleHandle.HandleLostToken.IsCancellationRequested ||
        _riderHandle.HandleLostToken.IsCancellationRequested;

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        _linkedSource.Dispose();

        // Released in the reverse order of acquisition. One failed release does not keep the other lock held.
        await _lockReleaseService.TryReleaseAsync(_riderHandle);
        await _lockReleaseService.TryReleaseAsync(_vehicleHandle);
    }
}
