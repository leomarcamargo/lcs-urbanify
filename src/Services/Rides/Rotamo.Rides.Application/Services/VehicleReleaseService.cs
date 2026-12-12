using Microsoft.Extensions.Logging;
using Rotamo.Rides.Application.Clients.Fleet;
using Rotamo.Rides.Application.Services.Abstractions;

namespace Rotamo.Rides.Application.Services;

/// <summary>The Fleet-backed implementation of <see cref="IVehicleReleaseService"/>.</summary>
/// <param name="fleetClient">The Fleet service.</param>
/// <param name="timeProvider">The clock, used for the wait between attempts.</param>
/// <param name="logger">Where a failed release is logged.</param>
public sealed partial class VehicleReleaseService(
    IFleetClient fleetClient,
    TimeProvider timeProvider,
    ILogger<VehicleReleaseService> logger)
    : IVehicleReleaseService
{
    private const int Attempts = 3;
    private static readonly TimeSpan _attemptTimeout = TimeSpan.FromSeconds(5);
    private static readonly TimeSpan _retryDelay = TimeSpan.FromMilliseconds(200);

    /// <inheritdoc />
    public async Task TryReleaseAsync(
        Guid vehicleId,
        Guid rideId)
    {
        for (var attempt = 1; attempt <= Attempts; attempt++)
        {
            using var timeout = new CancellationTokenSource(_attemptTimeout);

            try
            {
                await fleetClient.ReleaseReservationAsync(vehicleId, rideId, timeout.Token);
                return;
            }
            catch (Exception exception)
            {
                LogReleaseFailed(logger, exception, vehicleId, rideId, attempt, Attempts);
            }

            if (attempt < Attempts)
                await Task.Delay(_retryDelay * attempt, timeProvider, timeout.Token);
        }
    }

    [LoggerMessage(
        Level = LogLevel.Warning,
        Message = "The vehicle {VehicleId} of ride {RideId} could not be released in Fleet (attempt {Attempt} of {Attempts})")]
    private static partial void LogReleaseFailed(
        ILogger logger,
        Exception exception,
        Guid vehicleId,
        Guid rideId,
        int attempt,
        int attempts);
}
