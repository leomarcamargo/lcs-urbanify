using Rotamo.Fleet.Domain.Enums;

namespace Rotamo.Fleet.Application.Dtos;

/// <summary>A vehicle as returned by the use cases.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Plate">The license plate.</param>
/// <param name="Model">The model.</param>
/// <param name="Category">The class of the vehicle.</param>
/// <param name="EnergyType">What moves the vehicle.</param>
/// <param name="Status">The current status.</param>
public sealed record VehicleDto(
    Guid Id,
    string Plate,
    string Model,
    VehicleCategory Category,
    EnergyType EnergyType,
    VehicleStatus Status);
