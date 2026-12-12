using Rotamo.Rides.Application.Abstractions;
using Rotamo.Rides.Application.Dtos;
using Rotamo.Rides.Application.Enums;

namespace Rotamo.Rides.Tests.Fakes;

/// <summary>A Fleet client that records the releases and can fail them. Its other calls are not used.</summary>
public sealed class FakeFleetClient : IFleetClient
{
    /// <summary>Gets the releases received, in order.</summary>
    public List<(Guid VehicleId, Guid RideId)> Releases { get; } = [];

    /// <summary>Gets or sets whether a release fails, as when Fleet is unreachable.</summary>
    public bool ThrowOnRelease { get; set; }

    /// <summary>Gets the token of the last release.</summary>
    public CancellationToken LastReleaseToken { get; private set; }

    public Task ReleaseReservationAsync(
        Guid vehicleId,
        Guid rideId,
        CancellationToken cancellationToken)
    {
        Releases.Add((vehicleId, rideId));
        LastReleaseToken = cancellationToken;

        return ThrowOnRelease
            ? Task.FromException(new HttpRequestException("Fleet is unreachable."))
            : Task.CompletedTask;
    }

    public Task<FleetVehicleStatus> GetVehicleStatusAsync(
        Guid vehicleId,
        CancellationToken cancellationToken) =>
        throw new NotSupportedException();

    public Task<FleetTelemetryDto> GetLatestTelemetryAsync(
        Guid vehicleId,
        CancellationToken cancellationToken) =>
        throw new NotSupportedException();

    public Task ReserveVehicleAsync(
        Guid vehicleId,
        Guid rideId,
        CancellationToken cancellationToken) =>
        throw new NotSupportedException();

    public Task ConfirmReservationAsync(
        Guid vehicleId,
        Guid rideId,
        CancellationToken cancellationToken) =>
        throw new NotSupportedException();
}
