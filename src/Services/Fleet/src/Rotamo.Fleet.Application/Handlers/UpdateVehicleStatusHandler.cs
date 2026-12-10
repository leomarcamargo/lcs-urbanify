using Rotamo.Fleet.Domain.Abstractions;
using Rotamo.Fleet.Domain.Entities;
using Rotamo.Fleet.Domain.Enums;
using Rotamo.Fleet.Domain.Exceptions;

namespace Rotamo.Fleet.Application.Handlers;

/// <summary>Changes the status of a vehicle.</summary>
/// <param name="vehicles">The vehicle repository.</param>
public sealed class UpdateVehicleStatusHandler(IVehicleRepository vehicles)
{
    /// <summary>Runs the use case.</summary>
    /// <param name="id">The vehicle identifier.</param>
    /// <param name="status">The new status.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>A task that completes when the status is stored.</returns>
    /// <exception cref="EntityNotFoundException">The vehicle does not exist.</exception>
    public async Task HandleAsync(
        Guid id,
        VehicleStatus status,
        CancellationToken cancellationToken)
    {
        var vehicle = await vehicles.FindByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw new EntityNotFoundException(nameof(Vehicle), id);

        vehicle.Status = status;
        await vehicles.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
