using Medallion.Threading;
using Mediator;
using Rotamo.Domain.Core.Exceptions;
using Rotamo.Rides.Application.Abstractions;
using Rotamo.Rides.Application.Dtos;
using Rotamo.Rides.Application.Enums;
using Rotamo.Rides.Application.Mappings;
using Rotamo.Rides.Domain.Abstractions;
using Rotamo.Rides.Domain.Entities;

namespace Rotamo.Rides.Application.Commands.StartRide;

/// <summary>Handles <see cref="StartRideCommand"/>. A lock per vehicle serializes concurrent starts.</summary>
/// <param name="rideRepository">The ride repository.</param>
/// <param name="fleetClient">The Fleet service.</param>
/// <param name="distributedLockProvider">The distributed lock provider.</param>
/// <param name="timeProvider">The clock.</param>
public sealed class StartRideCommandHandler(
    IRideRepository rideRepository,
    IFleetClient fleetClient,
    IDistributedLockProvider distributedLockProvider,
    TimeProvider timeProvider)
    : IRequestHandler<StartRideCommand, RideDto>
{
    /// <summary>Gets the name of the lock that guards a vehicle.</summary>
    /// <param name="vehicleId">The vehicle identifier.</param>
    /// <returns>The lock name.</returns>
    public static string LockNameFor(Guid vehicleId) => $"rides:lock:vehicle:{vehicleId}";

    /// <inheritdoc />
    public async ValueTask<RideDto> Handle(
        StartRideCommand request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var vehicleId = request.VehicleId;

        // No waiting: a second start for the same vehicle is refused at once.
        await using var handle = await distributedLockProvider
            .TryAcquireLockAsync(LockNameFor(vehicleId), cancellationToken: cancellationToken);

        if (handle is null)
            throw new BusinessException("Another ride is being started for this vehicle. Try again later");

        // A fast answer for the rider, before the call to Fleet. The unique index is the final guarantee.
        var riderHasActiveRide = await rideRepository.HasActiveRideForRiderAsync(request.RiderId, cancellationToken);
        if (riderHasActiveRide)
            throw new BusinessException($"Rider '{request.RiderId}' already has a ride in progress");

        var vehicleStatus = await fleetClient.GetVehicleStatusAsync(vehicleId, cancellationToken);
        if (vehicleStatus != FleetVehicleStatus.Available)
            throw new BusinessException($"Vehicle '{vehicleId}' is not available. Current status: {vehicleStatus}");

        // A fast answer for the vehicle. The unique index of the database is the final guarantee.
        var vehicleHasActiveRide = await rideRepository.HasActiveRideAsync(vehicleId, cancellationToken);
        if (vehicleHasActiveRide)
            throw new BusinessException($"Vehicle '{vehicleId}' already has a ride in progress");

        // Pending to in progress is immediate until the vehicle is unlocked through events.
        var ride = Ride.Request(vehicleId, request.RiderId);
        ride.Start(timeProvider);
        await rideRepository.AddAsync(ride, cancellationToken);

        return ride.ToDto();
    }
}
