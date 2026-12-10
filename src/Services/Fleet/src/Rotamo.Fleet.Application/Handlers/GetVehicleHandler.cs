using Rotamo.Fleet.Domain.Abstractions;
using Rotamo.Fleet.Domain.Entities;
using Rotamo.Fleet.Domain.Exceptions;

namespace Rotamo.Fleet.Application.Handlers;

/// <summary>Reads one vehicle.</summary>
/// <param name="vehicles">The vehicle repository.</param>
public sealed class GetVehicleHandler(IVehicleRepository vehicles)
{
    /// <summary>Runs the use case.</summary>
    /// <param name="id">The vehicle identifier.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The vehicle.</returns>
    /// <exception cref="EntityNotFoundException">The vehicle does not exist.</exception>
    public async Task<Vehicle> HandleAsync(
        Guid id,
        CancellationToken cancellationToken) =>
        await vehicles.FindByIdAsync(id, cancellationToken).ConfigureAwait(false)
        ?? throw new EntityNotFoundException(nameof(Vehicle), id);
}
