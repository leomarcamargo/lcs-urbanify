using Mediator;
using Rotamo.Rides.Application.Dtos;

namespace Rotamo.Rides.Application.Queries.GetAllRides;

/// <summary>Lists every ride, the most recent first.</summary>
public sealed record GetAllRidesQuery : IRequest<IReadOnlyList<RideDto>>;
