using LCS.Urbanify.Rides.API.Data.Contexts;
using LCS.Urbanify.Rides.API.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LCS.Urbanify.Rides.API.Data.Repositories;

public class RideRepository(RidesDbContext context)
{
    public async Task<Ride?> GetByIdAsync(Guid id)
    {
        return await context.Rides.FindAsync(id);
    }

    public async Task<List<Ride>> GetByVehicleIdAsync(Guid vehicleId)
    {
        return await context.Rides
            .Where(r => r.VehicleId == vehicleId)
            .OrderByDescending(r => r.StartedAt)
            .ToListAsync();
    }

    public async Task<List<Ride>> GetAllAsync()
    {
        return await context.Rides
            .OrderByDescending(r => r.StartedAt)
            .ToListAsync();
    }

    public async Task AddAsync(Ride ride)
    {
        await context.Rides.AddAsync(ride);
        await SaveChangesAsync();
    }

    public async Task SaveChangesAsync()
    {
        await context.SaveChangesAsync();
    }
}