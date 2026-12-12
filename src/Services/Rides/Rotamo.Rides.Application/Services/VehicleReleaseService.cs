using Microsoft.Extensions.Logging;
using Rotamo.Rides.Application.Abstractions;

namespace Rotamo.Rides.Application.Services;

/// <summary>The Fleet-backed implementation of <see cref="IVehicleReleaseService"/>.</summary>
/// <param name="fleetClient">The Fleet service.</param>
/// <param name="logger">Where a failed release is logged.</param>
public sealed partial class VehicleReleaseService(
    IFleetClient fleetClient,
    ILogger<VehicleReleaseService> logger)
    : IVehicleReleaseService
{
    private static readonly TimeSpan _releaseTimeout = TimeSpan.FromSeconds(5);

    /// <inheritdoc />
    public async Task<bool> TryReleaseAsync(
        Guid vehicleId,
        Guid rideId)
    {
        using var timeout = new CancellationTokenSource(_releaseTimeout);

        try
        {
            await fleetClient.ReleaseReservationAsync(vehicleId, rideId, timeout.Token);
            return true;
        }
        catch (Exception exception)
        {
            LogReleaseFailed(logger, exception, vehicleId, rideId);
            return false;
        }
    }

    [LoggerMessage(
        Level = LogLevel.Warning,
        Message = "The vehicle {VehicleId} of ride {RideId} could not be released in Fleet")]
    private static partial void LogReleaseFailed(
        ILogger logger,
        Exception exception,
        Guid vehicleId,
        Guid rideId);
}
