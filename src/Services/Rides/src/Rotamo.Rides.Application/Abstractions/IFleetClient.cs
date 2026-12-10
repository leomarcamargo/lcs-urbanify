using Rotamo.Rides.Application.Enums;
using Rotamo.Rides.Domain.Exceptions;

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

    /// <summary>Changes the status of a vehicle.</summary>
    /// <param name="vehicleId">The vehicle identifier.</param>
    /// <param name="status">The new status.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when Fleet accepts the change.</returns>
    Task UpdateVehicleStatusAsync(
        Guid vehicleId,
        FleetVehicleStatus status,
        CancellationToken cancellationToken);
}
