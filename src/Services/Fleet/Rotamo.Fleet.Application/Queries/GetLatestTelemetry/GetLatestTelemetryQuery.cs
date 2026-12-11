using Mediator;
using Rotamo.Fleet.Application.Dtos;

namespace Rotamo.Fleet.Application.Queries.GetLatestTelemetry;

/// <summary>Reads the latest telemetry of a vehicle.</summary>
/// <param name="VehicleId">The vehicle.</param>
public sealed record GetLatestTelemetryQuery(Guid VehicleId) : IRequest<TelemetryDto>;
