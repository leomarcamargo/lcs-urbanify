namespace Rotamo.Fleet.Application.Dtos;

/// <summary>A reservation as returned by the use cases. It is the same for every repetition of a request.</summary>
/// <param name="RideId">The ride that holds the vehicle.</param>
/// <param name="VehicleId">The reserved vehicle.</param>
/// <param name="ExpiresAt">Until when the ride can be confirmed.</param>
public sealed record ReservationDto(
    Guid RideId,
    Guid VehicleId,
    DateTimeOffset ExpiresAt);
