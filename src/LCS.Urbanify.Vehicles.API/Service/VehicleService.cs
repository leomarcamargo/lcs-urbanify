using LCS.Urbanify.Core.LIB.Domain.Exceptions;
using LCS.Urbanify.Vehicles.API.Data.Repositories;
using LCS.Urbanify.Vehicles.API.Domain.Entities;

namespace LCS.Urbanify.Vehicles.API.Service;

public class VehicleService(VehicleRepository vehicleRepository)
{
    public async Task<List<Vehicle>> GetAllAsync()
    {
        return await vehicleRepository.GetAllAsync();
    }

    public async Task<Vehicle> GetByIdAsync(Guid id)
    {
        var vehicle = await vehicleRepository.GetByIdAsync(id);
        if (vehicle is null)
            throw new EntityNotFoundException(nameof(Vehicle), id);

        return vehicle;
    }

    public async Task<Vehicle> AddAsync(string plate, VehicleStatus status)
    {
        var existingVehicle = await vehicleRepository.GetByPlateAsync(plate);
        if (existingVehicle != null)
            throw new BusinessException($"A vehicle with plate '{plate}' already exists");
        
        var vehicle = new Vehicle
        {
            Id = Guid.NewGuid(),
            Plate = plate,
            Status = status
        };
        await vehicleRepository.AddAsync(vehicle);
        return vehicle;
    }

    public async Task UpdateStatusAsync(Guid vehicleId, VehicleStatus newStatus)
    {
        var vehicle = await vehicleRepository.GetByIdAsync(vehicleId);
        if (vehicle is null)
            throw new EntityNotFoundException(nameof(Vehicle), vehicleId);

        vehicle.Status = newStatus;
        await vehicleRepository.SaveChangesAsync();
    }
}