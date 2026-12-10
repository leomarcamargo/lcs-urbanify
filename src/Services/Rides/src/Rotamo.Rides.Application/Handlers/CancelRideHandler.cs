using Rotamo.Rides.Application.Abstractions;
using Rotamo.Rides.Application.Enums;
using Rotamo.Rides.Domain.Abstractions;
using Rotamo.Rides.Domain.Entities;
using Rotamo.Rides.Domain.Enums;
using Rotamo.Rides.Domain.Exceptions;

namespace Rotamo.Rides.Application.Handlers;

/// <summary>Cancels a ride in progress and frees its vehicle.</summary>
/// <param name="rides">The ride repository.</param>
/// <param name="fleet">The Fleet service.</param>
/// <param name="timeProvider">The clock.</param>
public sealed class CancelRideHandler(
    IRideRepository rides,
    IFleetClient fleet,
    TimeProvider timeProvider)
{
    /// <summary>Runs the use case.</summary>
    /// <param name="id">The ride identifier.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The updated ride.</returns>
    /// <exception cref="EntityNotFoundException">The ride does not exist.</exception>
    /// <exception cref="BusinessException">The ride is not in progress.</exception>
    public async Task<Ride> HandleAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var ride = await rides.FindByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw new EntityNotFoundException(nameof(Ride), id);

        if (ride.Status != RideStatus.Started)
        {
            throw new BusinessException("Only rides in progress can be cancelled");
        }

        ride.Status = RideStatus.Cancelled;
        ride.FinishedAt = timeProvider.GetUtcNow();
        await rides.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        // The ride is already stored: a caller that gives up now must not leave the vehicle in use.
        await fleet.UpdateVehicleStatusAsync(ride.VehicleId, FleetVehicleStatus.Available, CancellationToken.None).ConfigureAwait(false);

        return ride;
    }
}
