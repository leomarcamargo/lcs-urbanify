using Mediator;
using Rotamo.Rides.Application.Dtos;

namespace Rotamo.Rides.Application.Queries.GetRideById;

/// <summary>Reads one ride.</summary>
/// <param name="Id">The ride identifier.</param>
public sealed record GetRideByIdQuery(Guid Id) : IRequest<RideDto>;
