using Rotamo.Fleet.Domain.Entities;

namespace Rotamo.Fleet.Domain.Abstractions;

/// <summary>Stores the vehicles.</summary>
public interface IVehicleRepository
{
    /// <summary>Lists every vehicle.</summary>
    /// <param name="cancellationToken">Cancels the query.</param>
    /// <returns>The vehicles.</returns>
    Task<IReadOnlyList<Vehicle>> GetAllAsync(CancellationToken cancellationToken);

    /// <summary>Finds a vehicle by identifier.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">Cancels the query.</param>
    /// <returns>The vehicle, or <see langword="null"/>.</returns>
    Task<Vehicle?> FindByIdAsync(
        Guid id,
        CancellationToken cancellationToken);

    /// <summary>Checks whether a plate is already registered.</summary>
    /// <param name="plate">The license plate.</param>
    /// <param name="cancellationToken">Cancels the query.</param>
    /// <returns><see langword="true"/> when a vehicle has the plate.</returns>
    Task<bool> PlateExistsAsync(
        string plate,
        CancellationToken cancellationToken);

    /// <summary>Adds a vehicle and saves it.</summary>
    /// <param name="vehicle">The vehicle.</param>
    /// <param name="cancellationToken">Cancels the save.</param>
    /// <returns>A task that completes when the vehicle is stored.</returns>
    Task AddAsync(
        Vehicle vehicle,
        CancellationToken cancellationToken);

    /// <summary>Saves the changes made to loaded vehicles.</summary>
    /// <param name="cancellationToken">Cancels the save.</param>
    /// <returns>A task that completes when the changes are stored.</returns>
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
