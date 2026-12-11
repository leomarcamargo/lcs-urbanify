using Mediator;
using Rotamo.Fleet.Application.Dtos;

namespace Rotamo.Fleet.Application.Commands.ReserveVehicle;

/// <summary>Holds a vehicle for a ride. Repeating it for the same ride returns the same reservation.</summary>
/// <param name="VehicleId">The vehicle.</param>
/// <param name="RideId">The ride, which is also the idempotency key.</param>
public sealed record ReserveVehicleCommand(
    Guid VehicleId,
    Guid RideId) : IRequest<ReservationDto>;
