using Medallion.Threading;
using Mediator;
using Rotamo.Domain.Core.Exceptions;
using Rotamo.Rides.Application.Abstractions;
using Rotamo.Rides.Application.Dtos;
using Rotamo.Rides.Application.Enums;
using Rotamo.Rides.Application.Mappings;
using Rotamo.Rides.Domain.Abstractions;
using Rotamo.Rides.Domain.Entities;
using Rotamo.Rides.Domain.Enums;

namespace Rotamo.Rides.Application.Commands.StartRide;

/// <summary>Handles <see cref="StartRideCommand"/>. A lock per vehicle serializes concurrent starts.</summary>
/// <param name="rides">The ride repository.</param>
/// <param name="fleet">The Fleet service.</param>
/// <param name="locks">The distributed lock provider.</param>
/// <param name="timeProvider">The clock.</param>
public sealed class StartRideCommandHandler(
    IRideRepository rides,
    IFleetClient fleet,
    IDistributedLockProvider locks,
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

        return ride.ToDto();
    }
}
