namespace Rotamo.Fleet.Application.Dtos;

/// <summary>A telemetry reading of a vehicle.</summary>
/// <param name="VehicleId">The vehicle.</param>
/// <param name="OdometerKm">The distance driven, in kilometers.</param>
/// <param name="EnergyPercent">The battery or fuel level, from 0 to 100.</param>
/// <param name="RecordedAt">When it was read.</param>
public sealed record TelemetryDto(
    Guid VehicleId,
    decimal OdometerKm,
    int EnergyPercent,
    DateTimeOffset RecordedAt);
