using Mediator;
using Rotamo.Rides.Application.Dtos;

namespace Rotamo.Rides.Application.Queries.GetRidesByVehicle;

/// <summary>Lists the rides of one vehicle, the most recent first.</summary>
/// <param name="VehicleId">The vehicle identifier.</param>
public sealed record GetRidesByVehicleQuery(Guid VehicleId) : IRequest<IReadOnlyList<RideDto>>;
