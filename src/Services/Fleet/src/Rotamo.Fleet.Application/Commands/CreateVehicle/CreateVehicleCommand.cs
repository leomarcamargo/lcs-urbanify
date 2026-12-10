using Mediator;
using Rotamo.Fleet.Application.Dtos;
using Rotamo.Fleet.Domain.Enums;

namespace Rotamo.Fleet.Application.Commands.CreateVehicle;

/// <summary>Adds a vehicle to the fleet.</summary>
/// <param name="Plate">The license plate.</param>
/// <param name="Status">The initial status.</param>
public sealed record CreateVehicleCommand(
    string Plate,
    VehicleStatus Status) : IRequest<VehicleDto>;
