using Mediator;
using Rotamo.Fleet.Application.Dtos;

namespace Rotamo.Fleet.Application.Queries.GetVehicleById;

/// <summary>Reads one vehicle.</summary>
/// <param name="Id">The vehicle identifier.</param>
public sealed record GetVehicleByIdQuery(Guid Id) : IRequest<VehicleDto>;
