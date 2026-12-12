namespace Rotamo.Rides.Application.Clients.Fleet.Models;

/// <summary>The part of a Fleet ProblemDetails body that explains a conflict.</summary>
/// <param name="Detail">What Fleet says went wrong.</param>
internal sealed record FleetProblemResponse(string? Detail);
