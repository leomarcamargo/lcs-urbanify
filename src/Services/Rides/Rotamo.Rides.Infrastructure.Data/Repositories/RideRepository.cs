using Microsoft.EntityFrameworkCore;
using Rotamo.Rides.Domain.Abstractions;
using Rotamo.Rides.Domain.Entities;
using Rotamo.Rides.Domain.Enums;
using Rotamo.Rides.Infrastructure.Data.Contexts;

namespace Rotamo.Rides.Infrastructure.Data.Repositories;

/// <summary>The SQL Server implementation of <see cref="IRideRepository"/>.</summary>
/// <param name="ridesDbContext">The database context.</param>
internal sealed class RideRepository(RidesDbContext ridesDbContext) : IRideRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<Ride>> GetAllAsync(CancellationToken cancellationToken) =>
        await ridesDbContext.Rides
            .AsNoTracking()
            .OrderByDescending(ride => ride.StartedAt)
            .ToListAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlyList<Ride>> GetByVehicleIdAsync(
        Guid vehicleId,
        CancellationToken cancellationToken) =>
        await ridesDbContext.Rides
            .AsNoTracking()
            .Where(ride => ride.VehicleId == vehicleId)
            .OrderByDescending(ride => ride.StartedAt)
            .ToListAsync(cancellationToken);

    /// <inheritdoc />
    public Task<bool> HasActiveRideAsync(
        Guid vehicleId,
        CancellationToken cancellationToken) =>
        ridesDbContext.Rides.AnyAsync(
            ride => ride.VehicleId == vehicleId && ride.Status == RideStatus.Started,
            cancellationToken);

    /// <inheritdoc />
    public async Task<Ride?> FindByIdAsync(
        Guid id,
        CancellationToken cancellationToken) =>
        await ridesDbContext.Rides.FindAsync([id], cancellationToken);

    /// <inheritdoc />
    public async Task AddAsync(
        Ride ride,
        CancellationToken cancellationToken)
    {
        ridesDbContext.Rides.Add(ride);
        await ridesDbContext.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public Task SaveChangesAsync(CancellationToken cancellationToken) => ridesDbContext.SaveChangesAsync(cancellationToken);
}
