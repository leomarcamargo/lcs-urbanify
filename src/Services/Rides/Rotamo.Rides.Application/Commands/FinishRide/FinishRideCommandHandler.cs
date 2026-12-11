using Mediator;
using Rotamo.Domain.Core.Exceptions;
using Rotamo.Rides.Application.Dtos;
using Rotamo.Rides.Application.Mappings;
using Rotamo.Rides.Domain.Abstractions;
using Rotamo.Rides.Domain.Entities;
using Rotamo.Rides.Domain.Enums;

namespace Rotamo.Rides.Application.Commands.FinishRide;

/// <summary>Handles <see cref="FinishRideCommand"/>.</summary>
/// <param name="rideRepository">The ride repository.</param>
/// <param name="timeProvider">The clock.</param>
public sealed class FinishRideCommandHandler(
    IRideRepository rideRepository,
    TimeProvider timeProvider)
    : IRequestHandler<FinishRideCommand, RideDto>
{
    /// <inheritdoc />
    public async ValueTask<RideDto> Handle(
        FinishRideCommand request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var ride = await rideRepository.FindByIdAsync(request.Id, cancellationToken)
            ?? throw new EntityNotFoundException(nameof(Ride), request.Id);

        if (ride.Status != RideStatus.Started)
        {
            throw new BusinessException("Ride is not in progress");
        }

        ride.Status = RideStatus.Finished;
        ride.FinishedAt = timeProvider.GetUtcNow();
        await rideRepository.SaveChangesAsync(cancellationToken);

        return ride.ToDto();
    }
}
