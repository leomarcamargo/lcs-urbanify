using Rotamo.Rides.Application.Enums;

namespace Rotamo.Rides.API.Clients.Dtos;

/// <summary>The body of the Fleet <c>/api/v1/vehicles/{id}/status</c> route.</summary>
/// <param name="Status">The vehicle status.</param>
internal sealed record FleetVehicleStatusDto(FleetVehicleStatus Status);
