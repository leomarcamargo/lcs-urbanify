using Rotamo.Fleet.Domain.Entities;
using Rotamo.Fleet.Domain.Enums;

namespace Rotamo.Fleet.API.Dtos;

/// <summary>A vehicle as returned by the API.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Plate">The license plate.</param>
/// <param name="Status">The current status.</param>
public sealed record VehicleResponse(
    Guid Id,
    string Plate,
    VehicleStatus Status)
{
    /// <summary>Maps a vehicle.</summary>
    /// <param name="vehicle">The vehicle.</param>
    /// <returns>The response.</returns>
    public static VehicleResponse From(Vehicle vehicle)
    {
        ArgumentNullException.ThrowIfNull(vehicle);

        return new VehicleResponse(vehicle.Id, vehicle.Plate, vehicle.Status);
    }
}
