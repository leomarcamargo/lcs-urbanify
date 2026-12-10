using Rotamo.Rides.Domain.Entities;
using Rotamo.Rides.Domain.Enums;

namespace Rotamo.Rides.API.Dtos;

/// <summary>A ride as returned by the API.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="VehicleId">The vehicle used.</param>
/// <param name="StartedAt">When it started.</param>
/// <param name="FinishedAt">When it was finished or cancelled.</param>
/// <param name="Status">The current status.</param>
public sealed record RideResponse(
    Guid Id,
    Guid VehicleId,
    DateTimeOffset StartedAt,
    DateTimeOffset? FinishedAt,
    RideStatus Status)
{
    /// <summary>Maps a ride.</summary>
    /// <param name="ride">The ride.</param>
    /// <returns>The response.</returns>
    public static RideResponse From(Ride ride)
    {
        ArgumentNullException.ThrowIfNull(ride);

        return new RideResponse(ride.Id, ride.VehicleId, ride.StartedAt, ride.FinishedAt, ride.Status);
    }
}
