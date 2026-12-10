using Rotamo.Fleet.Domain.Enums;

namespace Rotamo.Fleet.API.Dtos;

/// <summary>The body of <c>PATCH /vehicles/{id}/status</c>.</summary>
/// <param name="Status">The new status.</param>
public sealed record UpdateVehicleStatusRequest(VehicleStatus Status);
