using Rotamo.Fleet.Domain.Enums;

namespace Rotamo.Fleet.API.Dtos;

/// <summary>The body of <c>POST /vehicles</c>.</summary>
public sealed record CreateVehicleRequest
{
    /// <summary>The license plate.</summary>
    public required string Plate { get; init; }

    /// <summary>The initial status.</summary>
    public VehicleStatus Status { get; init; }
}
