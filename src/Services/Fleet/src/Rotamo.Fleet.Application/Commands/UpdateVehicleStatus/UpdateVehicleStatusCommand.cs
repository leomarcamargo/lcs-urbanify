using Mediator;
using Rotamo.Fleet.Domain.Enums;

namespace Rotamo.Fleet.Application.Commands.UpdateVehicleStatus;

/// <summary>Changes the status of a vehicle.</summary>
/// <param name="Id">The vehicle identifier.</param>
/// <param name="Status">The new status.</param>
public sealed record UpdateVehicleStatusCommand(
    Guid Id,
    VehicleStatus Status) : IRequest;
