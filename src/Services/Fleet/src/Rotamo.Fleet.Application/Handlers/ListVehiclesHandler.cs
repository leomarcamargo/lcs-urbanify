using Rotamo.Fleet.Domain.Abstractions;
using Rotamo.Fleet.Domain.Entities;

namespace Rotamo.Fleet.Application.Handlers;

/// <summary>Lists the vehicles of the fleet.</summary>
/// <param name="vehicles">The vehicle repository.</param>
public sealed class ListVehiclesHandler(IVehicleRepository vehicles)
{
    /// <summary>Runs the use case.</summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>Every vehicle.</returns>
    public Task<IReadOnlyList<Vehicle>> HandleAsync(CancellationToken cancellationToken) =>
        vehicles.GetAllAsync(cancellationToken);
}
