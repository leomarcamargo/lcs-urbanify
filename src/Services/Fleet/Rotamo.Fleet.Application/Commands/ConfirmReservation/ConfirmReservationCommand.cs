using Mediator;

namespace Rotamo.Fleet.Application.Commands.ConfirmReservation;

/// <summary>Starts the ride of a reservation, which then no longer expires. Repeating it changes nothing.</summary>
/// <param name="VehicleId">The vehicle.</param>
/// <param name="RideId">The ride.</param>
public sealed record ConfirmReservationCommand(
    Guid VehicleId,
    Guid RideId) : IRequest<Unit>;
