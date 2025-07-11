using LCS.Urbanify.Core.LIB.Domain.Exceptions;
using LCS.Urbanify.Rides.API.Client.Vehicles;
using LCS.Urbanify.Rides.API.Client.Vehicles.DTO;
using LCS.Urbanify.Rides.API.Data.Repositories;
using LCS.Urbanify.Rides.API.Domain.Entities;
using LCS.Urbanify.Rides.API.DTO;
using RedLockNet;

namespace LCS.Urbanify.Rides.API.Service;

public class RideService(RideRepository rideRepository,
    VehiclesApiClient vehiclesApiClient,
    IDistributedLockFactory lockFactory)
{
    public async Task<Ride?> GetByIdAsync(Guid id)
    {
        return await rideRepository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<Ride>> GetByVehicleIdAsync(Guid vehicleId)
    {
        return await rideRepository.GetByVehicleIdAsync(vehicleId);
    }

    public async Task<List<Ride>> GetAllAsync()
    {
        return await rideRepository.GetAllAsync();
    }

    public async Task<Ride> StartRideAsync(CreateRideDto createRideDto)
    {
        var vehicleId = createRideDto.VehicleId;

        var lockKey = $"lock:vehicle:{vehicleId}";
        await using var redLock = await lockFactory.CreateLockAsync(lockKey, TimeSpan.FromSeconds(10));

        if (!redLock.IsAcquired)
            throw new BusinessException("Another ride is being started for this vehicle. Try again later");

        var vehicleStatus = await vehiclesApiClient.GetVehicleStatusAsync(vehicleId);
        if (vehicleStatus?.Status != VehicleStatusDto.Available)
            throw new BusinessException($"Vehicle '{vehicleId}' is not available. Current status: {vehicleStatus?.Status}");

        var ride = new Ride
        {
            VehicleId = vehicleId,
            StartedAt = DateTime.UtcNow,
            Status = RideStatus.Started
        };
        await rideRepository.AddAsync(ride);

        await vehiclesApiClient.UpdateStatusAsync(vehicleId, VehicleStatusDto.InRide);

        return ride;
    }

    public async Task<Ride> FinishRideAsync(Guid rideId)
    {
        var ride = await rideRepository.GetByIdAsync(rideId);
        if (ride == null)
            throw new EntityNotFoundException(nameof(Ride), rideId);

        if (ride.Status != RideStatus.Started)
            throw new BusinessException("Ride is not in progress");

        ride.Status = RideStatus.Finished;
        ride.FinishedAt = DateTime.UtcNow;
        await rideRepository.SaveChangesAsync();

        await vehiclesApiClient.UpdateStatusAsync(ride.VehicleId, VehicleStatusDto.Available);

        return ride;
    }

    public async Task<Ride> CancelRideAsync(Guid rideId)
    {
        var ride = await rideRepository.GetByIdAsync(rideId);
        if (ride == null)
            throw new EntityNotFoundException(nameof(Ride), rideId);

        if (ride.Status != RideStatus.Started)
            throw new BusinessException("Only rides in progress can be cancelled");

        ride.Status = RideStatus.Cancelled;
        ride.FinishedAt = DateTime.UtcNow;
        await rideRepository.SaveChangesAsync();

        await vehiclesApiClient.UpdateStatusAsync(ride.VehicleId, VehicleStatusDto.Available);

        return ride;
    }
}