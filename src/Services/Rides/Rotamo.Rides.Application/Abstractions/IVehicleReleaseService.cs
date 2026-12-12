namespace Rotamo.Rides.Application.Abstractions;

/// <summary>Releases the vehicle that a ride holds in Fleet, when the ride ends or its start fails.</summary>
public interface IVehicleReleaseService
{
    /// <summary>
    /// Releases the vehicle of a ride without throwing, and without observing the token of the request: the release
    /// compensates for a request that may have been cancelled. A release that fails is logged. Only an unconfirmed
    /// reservation expires on its own.
    /// </summary>
    /// <param name="vehicleId">The vehicle identifier.</param>
    /// <param name="rideId">The ride that holds the vehicle.</param>
    /// <returns><see langword="true"/> when Fleet released the vehicle.</returns>
    Task<bool> TryReleaseAsync(
        Guid vehicleId,
        Guid rideId);
}
