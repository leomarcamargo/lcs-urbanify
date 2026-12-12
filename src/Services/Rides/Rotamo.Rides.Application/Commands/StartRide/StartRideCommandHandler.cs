using Mediator;
using Rotamo.Domain.Core.Exceptions;
using Rotamo.Rides.Application.Abstractions;
using Rotamo.Rides.Application.Dtos;
using Rotamo.Rides.Application.Enums;
using Rotamo.Rides.Application.Locking;
using Rotamo.Rides.Application.Mappings;
using Rotamo.Rides.Domain.Abstractions;
using Rotamo.Rides.Domain.Entities;

namespace Rotamo.Rides.Application.Commands.StartRide;

/// <summary>
/// Handles <see cref="StartRideCommand"/>. Locks on the vehicle and on the rider serialize concurrent starts, and the
/// operation stops if either lock is lost. The vehicle is reserved and confirmed in Fleet before the ride is stored;
/// if anything fails after the reservation, it is released.
/// </summary>
/// <param name="rideRepository">The ride repository.</param>
/// <param name="fleetClient">The Fleet service.</param>
/// <param name="rideStartLock">The locks that serialize starts.</param>
/// <param name="timeProvider">The clock.</param>
/// <param name="vehicleReleaseService">Releases the vehicle when the start fails.</param>
public sealed class StartRideCommandHandler(
    IRideRepository rideRepository,
    IFleetClient fleetClient,
    RideStartLock rideStartLock,
    TimeProvider timeProvider,
    IVehicleReleaseService vehicleReleaseService)
    : IRequestHandler<StartRideCommand, RideDto>
{
    /// <inheritdoc />
    public async ValueTask<RideDto> Handle(
        StartRideCommand request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        // A contended lock is refused after a short wait, before Fleet or the database are touched.
        await using var rideStartLease = await rideStartLock
            .AcquireAsync(request.VehicleId, request.RiderId, cancellationToken);

        try
        {
            return await StartAsync(request, rideStartLease.Token, cancellationToken);
        }
        catch (OperationCanceledException) when (
            rideStartLease.IsLockLost &&
            !cancellationToken.IsCancellationRequested)
        {
            throw new BusinessException("The start was cancelled because its lock was lost. Try again");
        }
    }

    // The lease token stops the checks and the Fleet calls when a lock is lost. The write itself only observes the
    // request token: once it is sent, cancelling it could report a failure for a ride that was committed.
    private async ValueTask<RideDto> StartAsync(
        StartRideCommand request,
        CancellationToken leaseToken,
        CancellationToken cancellationToken)
    {
        var vehicleId = request.VehicleId;

        // A fast answer for the rider, before the call to Fleet. The unique index is the final guarantee.
        var riderHasActiveRide = await rideRepository.HasActiveRideForRiderAsync(request.RiderId, leaseToken);
        if (riderHasActiveRide)
            throw new BusinessException($"Rider '{request.RiderId}' already has a ride in progress");

        var vehicleStatus = await fleetClient.GetVehicleStatusAsync(vehicleId, leaseToken);
        if (vehicleStatus != FleetVehicleStatus.Available)
            throw new BusinessException($"Vehicle '{vehicleId}' is not available. Current status: {vehicleStatus}");

        // A fast answer for the vehicle. The unique index of the database is the final guarantee.
        var vehicleHasActiveRide = await rideRepository.HasActiveRideAsync(vehicleId, leaseToken);
        if (vehicleHasActiveRide)
            throw new BusinessException($"Vehicle '{vehicleId}' already has a ride in progress");

        // Pending to in progress is immediate until the vehicle is unlocked through events.
        var ride = Ride.Request(vehicleId, request.RiderId);
        ride.Start(timeProvider);

        try
        {
            // The ride id is the idempotency key of the reservation.
            await fleetClient.ReserveVehicleAsync(vehicleId, ride.Id, leaseToken);
            await fleetClient.ConfirmReservationAsync(vehicleId, ride.Id, leaseToken);
            leaseToken.ThrowIfCancellationRequested();
            await rideRepository.AddAsync(ride, cancellationToken);
        }
        catch
        {
            // Compensation: a reservation may exist even when its call failed, and releasing one that does not
            // exist is harmless. If the release fails too, an unconfirmed reservation expires on its own.
            await vehicleReleaseService.TryReleaseAsync(vehicleId, ride.Id);
            throw;
        }

        return ride.ToDto();
    }
}
