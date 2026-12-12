using Medallion.Threading;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Rotamo.Domain.Core.Exceptions;
using Rotamo.Rides.Application.Options;
using Rotamo.Rides.Application.Services.Abstractions;

namespace Rotamo.Rides.Application.Locking;

/// <summary>
/// Serializes ride starts for one vehicle and one rider. The locks are always taken in the same order (vehicle, then
/// rider), so two starts can never wait for each other. The locks only serialize: the unique indexes of the database
/// hold the rule when a lock is missing. When the lock store itself fails (Redis is down), the start goes on without
/// locks and is logged, so the database alone keeps the rule.
/// </summary>
/// <param name="distributedLockProvider">The distributed lock provider.</param>
/// <param name="rideLockOptions">How long to wait for each lock.</param>
/// <param name="lockReleaseService">Releases the locks without throwing.</param>
/// <param name="logger">Where a start that runs without locks is logged.</param>
public sealed partial class RideStartLock(
    IDistributedLockProvider distributedLockProvider,
    IOptions<RideLockOptions> rideLockOptions,
    ILockReleaseService lockReleaseService,
    ILogger<RideStartLock> logger)
{
    /// <summary>Gets the name of the lock that guards a vehicle.</summary>
    /// <param name="vehicleId">The vehicle identifier.</param>
    /// <returns>The lock name.</returns>
    public static string VehicleLockName(Guid vehicleId) => $"rides:lock:vehicle:{vehicleId}";

    /// <summary>Gets the name of the lock that guards a rider.</summary>
    /// <param name="riderId">The rider identifier.</param>
    /// <returns>The lock name.</returns>
    public static string RiderLockName(Guid riderId) => $"rides:lock:rider:{riderId}";

    /// <summary>Takes the vehicle lock and then the rider lock, or refuses the start.</summary>
    /// <param name="vehicleId">The vehicle identifier.</param>
    /// <param name="riderId">The rider identifier.</param>
    /// <param name="cancellationToken">The token of the caller.</param>
    /// <returns>
    /// The lease that holds both locks until it is disposed, or one that holds none when the lock store fails.
    /// </returns>
    /// <exception cref="BusinessException">Another start holds one of the locks.</exception>
    public async ValueTask<RideStartLease> AcquireAsync(
        Guid vehicleId,
        Guid riderId,
        CancellationToken cancellationToken)
    {
        var timeout = rideLockOptions.Value.AcquireTimeout;

        IDistributedSynchronizationHandle? vehicleHandle;
        try
        {
            vehicleHandle = await distributedLockProvider
                .TryAcquireLockAsync(VehicleLockName(vehicleId), timeout, cancellationToken);
        }
        catch (Exception exception) when (IsLockStoreFailure(exception, cancellationToken))
        {
            LogRunningWithoutLocks(logger, exception, vehicleId, riderId);
            return RideStartLease.WithoutLocks(cancellationToken);
        }

        if (vehicleHandle is null)
            throw new BusinessException($"Another ride is being started for vehicle '{vehicleId}'. Try again shortly");

        IDistributedSynchronizationHandle? riderHandle;
        try
        {
            riderHandle = await distributedLockProvider
                .TryAcquireLockAsync(RiderLockName(riderId), timeout, cancellationToken);
        }
        catch (Exception exception) when (IsLockStoreFailure(exception, cancellationToken))
        {
            await lockReleaseService.TryReleaseAsync(vehicleHandle);
            LogRunningWithoutLocks(logger, exception, vehicleId, riderId);
            return RideStartLease.WithoutLocks(cancellationToken);
        }
        catch
        {
            await lockReleaseService.TryReleaseAsync(vehicleHandle);
            throw;
        }

        if (riderHandle is null)
        {
            await lockReleaseService.TryReleaseAsync(vehicleHandle);
            throw new BusinessException($"Another ride is being started for rider '{riderId}'. Try again shortly");
        }

        return new RideStartLease(vehicleHandle, riderHandle, lockReleaseService, cancellationToken);
    }

    // A cancelled caller is not a failure of the store, and neither is a business refusal.
    private static bool IsLockStoreFailure(
        Exception exception,
        CancellationToken cancellationToken) =>
        exception is not (OperationCanceledException or BusinessException) &&
        !cancellationToken.IsCancellationRequested;

    [LoggerMessage(
        Level = LogLevel.Warning,
        Message = "The lock store failed; starting the ride of vehicle {VehicleId} and rider {RiderId} without locks. The database keeps the single active ride rule")]
    private static partial void LogRunningWithoutLocks(
        ILogger logger,
        Exception exception,
        Guid vehicleId,
        Guid riderId);
}
