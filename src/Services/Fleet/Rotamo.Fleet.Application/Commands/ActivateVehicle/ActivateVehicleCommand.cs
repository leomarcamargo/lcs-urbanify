using Mediator;
using Rotamo.Fleet.Application.Dtos;

namespace Rotamo.Fleet.Application.Commands.ActivateVehicle;

/// <summary>Offers a vehicle again after maintenance or unavailability.</summary>
/// <param name="Id">The vehicle identifier.</param>
public sealed record ActivateVehicleCommand(Guid Id) : IRequest<VehicleDto>;
