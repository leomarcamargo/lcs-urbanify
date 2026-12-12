namespace Rotamo.Rides.Application.Services.Abstractions;

/// <summary>Releases the vehicle that a ride holds in Fleet, when the ride ends or its start fails.</summary>
public interface IVehicleReleaseService
{
    /// <summary>
    /// Releases the vehicle of a ride without throwing, and without observing the token of the request: the release
    /// compensates for a request that may have been cancelled. A failed attempt is repeated a few times, and a release
    /// that still fails is logged. Only an unconfirmed reservation expires on its own.
    /// </summary>
    /// <param name="vehicleId">The vehicle identifier.</param>
    /// <param name="rideId">The ride that holds the vehicle.</param>
    /// <returns>A task that completes when the release was attempted.</returns>
    Task TryReleaseAsync(
        Guid vehicleId,
        Guid rideId);
}
