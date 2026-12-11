using Mediator;

namespace Rotamo.Fleet.Application.Commands.ReleaseReservation;

/// <summary>
/// Gives up the vehicle that a ride holds, reserved or in use. It changes nothing when the ride holds nothing.
/// </summary>
/// <param name="VehicleId">The vehicle.</param>
/// <param name="RideId">The ride.</param>
public sealed record ReleaseReservationCommand(
    Guid VehicleId,
    Guid RideId) : IRequest<Unit>;
