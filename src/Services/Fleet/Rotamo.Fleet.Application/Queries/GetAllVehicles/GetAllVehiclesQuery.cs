using Mediator;
using Rotamo.Fleet.Application.Dtos;

namespace Rotamo.Fleet.Application.Queries.GetAllVehicles;

/// <summary>Lists every vehicle.</summary>
public sealed record GetAllVehiclesQuery : IRequest<IReadOnlyList<VehicleDto>>;
