using Mediator;
using Rotamo.Rides.Application.Dtos;

namespace Rotamo.Rides.Application.Queries.GetRideById;

/// <summary>Reads one ride.</summary>
/// <param name="Id">The ride identifier.</param>
/// <param name="RiderId">The rider who owns the ride. A ride of another rider is not found.</param>
public sealed record GetRideByIdQuery(
    Guid Id,
    Guid RiderId) : IRequest<RideDto>;
