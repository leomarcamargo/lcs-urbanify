using Mediator;
using Rotamo.Fleet.Application.Dtos;

namespace Rotamo.Fleet.Application.Commands.PutVehicleInMaintenance;

/// <summary>Takes an idle vehicle out for maintenance.</summary>
/// <param name="Id">The vehicle identifier.</param>
public sealed record PutVehicleInMaintenanceCommand(Guid Id) : IRequest<VehicleDto>;
