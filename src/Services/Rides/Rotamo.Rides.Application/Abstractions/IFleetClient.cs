using Rotamo.Domain.Core.Exceptions;
using Rotamo.Rides.Application.Dtos;
using Rotamo.Rides.Application.Enums;

namespace Rotamo.Rides.Application.Abstractions;

/// <summary>The calls Rides makes to the Fleet service.</summary>
public interface IFleetClient
{
    /// <summary>Reads the status of a vehicle.</summary>
    /// <param name="vehicleId">The vehicle identifier.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The status.</returns>
    /// <exception cref="EntityNotFoundException">The vehicle does not exist.</exception>
    Task<FleetVehicleStatus> GetVehicleStatusAsync(
        Guid vehicleId,
        CancellationToken cancellationToken);

    /// <summary>Reads the latest telemetry of a vehicle.</summary>
    /// <param name="vehicleId">The vehicle identifier.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The reading.</returns>
    /// <exception cref="EntityNotFoundException">The vehicle does not exist.</exception>
    Task<FleetTelemetryDto> GetLatestTelemetryAsync(
        Guid vehicleId,
        CancellationToken cancellationToken);
}
