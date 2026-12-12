namespace Rotamo.Rides.Application.Clients.Fleet.Models;

/// <summary>A telemetry reading of a vehicle, as the Fleet <c>/api/v1/vehicles/{id}/telemetry/latest</c> route returns it.</summary>
/// <param name="OdometerKm">The odometer in kilometers.</param>
/// <param name="EnergyPercent">The battery or fuel level, from 0 to 100.</param>
public sealed record VehicleTelemetry(
    decimal OdometerKm,
    int EnergyPercent);
