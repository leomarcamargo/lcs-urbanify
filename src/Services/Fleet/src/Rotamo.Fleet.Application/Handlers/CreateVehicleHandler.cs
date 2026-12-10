using Rotamo.Fleet.Domain.Abstractions;
using Rotamo.Fleet.Domain.Entities;
using Rotamo.Fleet.Domain.Enums;
using Rotamo.Fleet.Domain.Exceptions;

namespace Rotamo.Fleet.Application.Handlers;

/// <summary>Adds a vehicle to the fleet.</summary>
/// <param name="vehicles">The vehicle repository.</param>
public sealed class CreateVehicleHandler(IVehicleRepository vehicles)
{
    /// <summary>Runs the use case.</summary>
    /// <param name="plate">The license plate.</param>
    /// <param name="status">The initial status.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The new vehicle.</returns>
    /// <exception cref="BusinessException">Another vehicle has the same plate.</exception>
    public async Task<Vehicle> HandleAsync(
        string plate,
        VehicleStatus status,
        CancellationToken cancellationToken)
    {
        if (await vehicles.PlateExistsAsync(plate, cancellationToken).ConfigureAwait(false))
        {
            throw new BusinessException($"A vehicle with plate '{plate}' already exists");
        }

        var vehicle = new Vehicle
        {
            Id = Guid.CreateVersion7(),
            Plate = plate,
            Status = status,
        };

        await vehicles.AddAsync(vehicle, cancellationToken).ConfigureAwait(false);
        return vehicle;
    }
}
