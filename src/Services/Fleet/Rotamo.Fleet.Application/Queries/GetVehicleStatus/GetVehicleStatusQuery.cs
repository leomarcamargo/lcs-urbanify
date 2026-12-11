using Mediator;

namespace Rotamo.Fleet.Application.Queries.GetVehicleStatus;

/// <summary>Reads the status of one vehicle.</summary>
/// <param name="Id">The vehicle identifier.</param>
public sealed record GetVehicleStatusQuery(Guid Id) : IRequest<GetVehicleStatusResult>;
