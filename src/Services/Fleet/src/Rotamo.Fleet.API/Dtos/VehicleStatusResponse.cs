using Rotamo.Fleet.Domain.Enums;

namespace Rotamo.Fleet.API.Dtos;

/// <summary>The body of <c>GET /vehicles/{id}/status</c>.</summary>
/// <param name="Status">The current status.</param>
public sealed record VehicleStatusResponse(VehicleStatus Status);
