using Mediator;
using Rotamo.Rides.Application.Dtos;

namespace Rotamo.Rides.Application.Commands.CancelRide;

/// <summary>Cancels a ride in progress.</summary>
/// <param name="Id">The ride identifier.</param>
/// <param name="RiderId">The rider who owns the ride. A ride of another rider is not found.</param>
public sealed record CancelRideCommand(
    Guid Id,
    Guid RiderId) : IRequest<RideDto>;
