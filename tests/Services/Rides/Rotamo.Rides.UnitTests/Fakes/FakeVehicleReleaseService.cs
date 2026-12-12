using Rotamo.Rides.Application.Services.Abstractions;

namespace Rotamo.Rides.UnitTests.Fakes;

/// <summary>Records the releases that were asked for.</summary>
public sealed class FakeVehicleReleaseService : IVehicleReleaseService
{
    /// <summary>Gets the releases asked for, in order.</summary>
    public List<(Guid VehicleId, Guid RideId)> Releases { get; } = [];

    public Task TryReleaseAsync(
        Guid vehicleId,
        Guid rideId)
    {
        Releases.Add((vehicleId, rideId));
        return Task.CompletedTask;
    }
}
