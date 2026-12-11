using Mediator;
using Rotamo.Rides.Application.Dtos;

namespace Rotamo.Rides.Application.Commands.StartRide;

/// <summary>Starts a ride on an available vehicle.</summary>
/// <param name="VehicleId">The vehicle to ride.</param>
public sealed record StartRideCommand(Guid VehicleId) : IRequest<RideDto>;
