using Microsoft.EntityFrameworkCore;
using Rotamo.Fleet.Domain.Abstractions;
using Rotamo.Fleet.Domain.Entities;
using Rotamo.Fleet.Infrastructure.Data.Contexts;

namespace Rotamo.Fleet.Infrastructure.Data.Repositories;

/// <summary>The SQL Server implementation of <see cref="IVehicleRepository"/>.</summary>
/// <param name="context">The database context.</param>
internal sealed class VehicleRepository(FleetDbContext context) : IVehicleRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<Vehicle>> GetAllAsync(CancellationToken cancellationToken) =>
        await context.Vehicles.AsNoTracking().ToListAsync(cancellationToken).ConfigureAwait(false);

    /// <inheritdoc />
    public async Task<Vehicle?> FindByIdAsync(
        Guid id,
        CancellationToken cancellationToken) =>
        await context.Vehicles.FindAsync([id], cancellationToken).ConfigureAwait(false);

    /// <inheritdoc />
    public Task<bool> PlateExistsAsync(
        string plate,
        CancellationToken cancellationToken) =>
        context.Vehicles.AnyAsync(vehicle => vehicle.Plate == plate, cancellationToken);

    /// <inheritdoc />
    public async Task AddAsync(
        Vehicle vehicle,
        CancellationToken cancellationToken)
    {
        context.Vehicles.Add(vehicle);
        await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public Task SaveChangesAsync(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);
}
