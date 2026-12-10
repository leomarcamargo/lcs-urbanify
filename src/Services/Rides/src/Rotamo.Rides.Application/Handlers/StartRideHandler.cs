using Medallion.Threading;
using Rotamo.Rides.Application.Abstractions;
using Rotamo.Rides.Application.Enums;
using Rotamo.Rides.Domain.Abstractions;
using Rotamo.Rides.Domain.Entities;
using Rotamo.Rides.Domain.Enums;
using Rotamo.Rides.Domain.Exceptions;

namespace Rotamo.Rides.Application.Handlers;

/// <summary>Starts a ride on an available vehicle. A lock per vehicle serializes concurrent starts.</summary>
/// <param name="rides">The ride repository.</param>
/// <param name="fleet">The Fleet service.</param>
/// <param name="locks">The distributed lock provider.</param>
/// <param name="timeProvider">The clock.</param>
public sealed class StartRideHandler(
    IRideRepository rides,
    IFleetClient fleet,
    IDistributedLockProvider locks,
    TimeProvider timeProvider)
{
    /// <summary>Gets the name of the lock that guards a vehicle.</summary>
    /// <param name="vehicleId">The vehicle identifier.</param>
    /// <returns>The lock name.</returns>
    public static string LockNameFor(Guid vehicleId) => $"rides:lock:vehicle:{vehicleId}";

    /// <summary>Runs the use case.</summary>
    /// <param name="vehicleId">The vehicle to ride.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The new ride.</returns>
    /// <exception cref="BusinessException">The vehicle is not available or another start holds its lock.</exception>
    /// <exception cref="EntityNotFoundException">The vehicle does not exist.</exception>
    public async Task<Ride> HandleAsync(
        Guid vehicleId,
        CancellationToken cancellationToken)
    {
        // No waiting: a second start for the same vehicle is refused at once.
        await using var handle = await locks
            .TryAcquireLockAsync(LockNameFor(vehicleId), cancellationToken: cancellationToken)
            .ConfigureAwait(false);

        if (handle is null)
        {
            throw new BusinessException("Another ride is being started for this vehicle. Try again later");
        }

        var vehicleStatus = await fleet.GetVehicleStatusAsync(vehicleId, cancellationToken).ConfigureAwait(false);
        if (vehicleStatus != FleetVehicleStatus.Available)
        {
            throw new BusinessException($"Vehicle '{vehicleId}' is not available. Current status: {vehicleStatus}");
        }

        var ride = new Ride
        {
            Id = Guid.CreateVersion7(),
            VehicleId = vehicleId,
            StartedAt = timeProvider.GetUtcNow(),
            Status = RideStatus.Started,
        };
        await rides.AddAsync(ride, cancellationToken).ConfigureAwait(false);

        // The ride is already stored: a caller that gives up now must not leave the vehicle marked as available.
        await fleet.UpdateVehicleStatusAsync(vehicleId, FleetVehicleStatus.InRide, CancellationToken.None).ConfigureAwait(false);

        return ride;
    }
}
