using Rotamo.Fleet.Domain.Enums;

namespace Rotamo.Fleet.Application.Queries.GetVehicleStatus;

/// <summary>The status of a vehicle.</summary>
/// <param name="Status">The current status.</param>
public sealed record GetVehicleStatusResult(VehicleStatus Status);
