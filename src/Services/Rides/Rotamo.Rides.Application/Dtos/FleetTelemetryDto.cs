namespace Rotamo.Rides.Application.Dtos;

/// <summary>A telemetry reading of a vehicle, as Fleet reports it.</summary>
/// <param name="OdometerKm">The odometer in kilometers.</param>
/// <param name="EnergyPercent">The battery or fuel level, from 0 to 100.</param>
public sealed record FleetTelemetryDto(
    decimal OdometerKm,
    int EnergyPercent);
