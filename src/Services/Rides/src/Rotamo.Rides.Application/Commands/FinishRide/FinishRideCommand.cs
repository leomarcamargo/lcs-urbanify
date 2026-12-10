using Mediator;
using Rotamo.Rides.Application.Dtos;

namespace Rotamo.Rides.Application.Commands.FinishRide;

/// <summary>Finishes a ride in progress and frees its vehicle.</summary>
/// <param name="Id">The ride identifier.</param>
public sealed record FinishRideCommand(Guid Id) : IRequest<RideDto>;
