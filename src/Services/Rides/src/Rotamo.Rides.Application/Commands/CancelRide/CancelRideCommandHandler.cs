using Mediator;
using Rotamo.Domain.Core.Exceptions;
using Rotamo.Rides.Application.Abstractions;
using Rotamo.Rides.Application.Dtos;
using Rotamo.Rides.Application.Enums;
using Rotamo.Rides.Application.Mappings;
using Rotamo.Rides.Domain.Abstractions;
using Rotamo.Rides.Domain.Entities;
using Rotamo.Rides.Domain.Enums;

namespace Rotamo.Rides.Application.Commands.CancelRide;

/// <summary>Handles <see cref="CancelRideCommand"/>.</summary>
/// <param name="rides">The ride repository.</param>
/// <param name="fleet">The Fleet service.</param>
/// <param name="timeProvider">The clock.</param>
public sealed class CancelRideCommandHandler(
    IRideRepository rides,
    IFleetClient fleet,
    TimeProvider timeProvider)
    : IRequestHandler<CancelRideCommand, RideDto>
{
    /// <inheritdoc />
    public async ValueTask<RideDto> Handle(
        CancelRideCommand request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var ride = await rides.FindByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw new EntityNotFoundException(nameof(Ride), request.Id);

        if (ride.Status != RideStatus.Started)
        {
            throw new BusinessException("Only rides in progress can be cancelled");
        }

        ride.Status = RideStatus.Cancelled;
        ride.FinishedAt = timeProvider.GetUtcNow();
        await rides.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        // The ride is already stored: a caller that gives up now must not leave the vehicle in use.
        await fleet.UpdateVehicleStatusAsync(ride.VehicleId, FleetVehicleStatus.Available, CancellationToken.None).ConfigureAwait(false);

        return ride.ToDto();
    }
}
