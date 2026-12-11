using Mediator;
using Rotamo.Fleet.Application.Dtos;
using Rotamo.Fleet.Domain.Enums;

namespace Rotamo.Fleet.Application.Commands.UpdateVehicle;

/// <summary>Changes the registration data of a vehicle.</summary>
/// <param name="Id">The vehicle identifier, taken from the route.</param>
/// <param name="Plate">The license plate.</param>
/// <param name="Model">The model.</param>
/// <param name="Category">The class of the vehicle.</param>
/// <param name="EnergyType">What moves the vehicle.</param>
public sealed record UpdateVehicleCommand(
    Guid Id,
    string Plate,
    string Model,
    VehicleCategory Category,
    EnergyType EnergyType) : IRequest<VehicleDto>;
