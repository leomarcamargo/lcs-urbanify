namespace Rotamo.Rides.API.Requests;

/// <summary>The body of the request to start a ride. The rider comes from the <c>X-Rider-Id</c> header.</summary>
/// <param name="VehicleId">The vehicle to ride.</param>
public sealed record StartRideRequest(Guid VehicleId);
