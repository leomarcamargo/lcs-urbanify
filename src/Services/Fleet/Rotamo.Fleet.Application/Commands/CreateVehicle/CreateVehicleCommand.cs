using Mediator;
using Rotamo.Fleet.Application.Dtos;
using Rotamo.Fleet.Domain.Enums;

namespace Rotamo.Fleet.Application.Commands.CreateVehicle;

/// <summary>Adds an available vehicle to the fleet.</summary>
/// <param name="Plate">The license plate.</param>
/// <param name="Model">The model.</param>
/// <param name="Category">The class of the vehicle.</param>
/// <param name="EnergyType">What moves the vehicle.</param>
public sealed record CreateVehicleCommand(
    string Plate,
    string Model,
    VehicleCategory Category,
    EnergyType EnergyType) : IRequest<VehicleDto>;
