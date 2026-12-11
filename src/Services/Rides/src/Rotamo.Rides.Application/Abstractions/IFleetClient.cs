using Rotamo.Domain.Core.Exceptions;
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
}
