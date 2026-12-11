using Mediator;

namespace Rotamo.Fleet.Application.Commands.ReleaseExpiredReservations;

/// <summary>Frees the vehicles whose reservation was not confirmed in time. Returns how many were freed.</summary>
public sealed record ReleaseExpiredReservationsCommand : IRequest<int>;
