namespace Rotamo.Rides.API.Dtos;

/// <summary>The body of <c>POST /rides</c>.</summary>
public sealed record CreateRideRequest
{
    /// <summary>The vehicle to ride.</summary>
    public required Guid VehicleId { get; init; }
}
