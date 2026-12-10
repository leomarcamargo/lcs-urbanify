using Rotamo.Rides.Domain.Enums;

namespace Rotamo.Rides.Application.Dtos;

/// <summary>A ride as returned by the use cases.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="VehicleId">The vehicle used.</param>
/// <param name="StartedAt">When it started.</param>
/// <param name="FinishedAt">When it was finished or cancelled.</param>
/// <param name="Status">The current status.</param>
public sealed record RideDto(
    Guid Id,
    Guid VehicleId,
    DateTimeOffset StartedAt,
    DateTimeOffset? FinishedAt,
    RideStatus Status);
