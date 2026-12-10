using Mediator;
using Rotamo.Rides.Application.Dtos;

namespace Rotamo.Rides.Application.Commands.CancelRide;

/// <summary>Cancels a ride in progress and frees its vehicle.</summary>
/// <param name="Id">The ride identifier.</param>
public sealed record CancelRideCommand(Guid Id) : IRequest<RideDto>;
