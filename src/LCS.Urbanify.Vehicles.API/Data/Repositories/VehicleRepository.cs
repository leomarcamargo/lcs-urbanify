using LCS.Urbanify.Vehicles.API.Data.Contexts;
using LCS.Urbanify.Vehicles.API.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LCS.Urbanify.Vehicles.API.Data.Repositories;

public class VehicleRepository(VehiclesDbContext context)
{
    public async Task<List<Vehicle>> GetAllAsync()
    {
        return await context.Vehicles.ToListAsync();
    }

    public async Task<Vehicle?> GetByIdAsync(Guid id)
    {
        return await context.Vehicles.FindAsync(id);
    }

    public async Task AddAsync(Vehicle vehicle)
    {
        await context.Vehicles.AddAsync(vehicle);
        await SaveChangesAsync();
    }

    public async Task<Vehicle?> GetByPlateAsync(string plate)
    {
        return await context.Vehicles.FirstOrDefaultAsync(v => v.Plate == plate);
    }

    public async Task SaveChangesAsync()
    {
        await context.SaveChangesAsync();
    }
}