using Rotamo.Rides.Domain.Abstractions;
using Rotamo.Rides.Domain.Entities;

namespace Rotamo.Rides.Application.Handlers;

/// <summary>Lists the rides of one vehicle.</summary>
/// <param name="rides">The ride repository.</param>
public sealed class ListVehicleRidesHandler(IRideRepository rides)
{
    /// <summary>Runs the use case.</summary>
    /// <param name="vehicleId">The vehicle identifier.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The rides, the most recent first.</returns>
    public Task<IReadOnlyList<Ride>> HandleAsync(
        Guid vehicleId,
        CancellationToken cancellationToken) =>
        rides.GetByVehicleIdAsync(vehicleId, cancellationToken);
}
