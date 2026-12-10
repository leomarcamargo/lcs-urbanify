using Rotamo.Rides.Domain.Abstractions;
using Rotamo.Rides.Domain.Entities;

namespace Rotamo.Rides.Application.Handlers;

/// <summary>Lists every ride.</summary>
/// <param name="rides">The ride repository.</param>
public sealed class ListRidesHandler(IRideRepository rides)
{
    /// <summary>Runs the use case.</summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The rides, the most recent first.</returns>
    public Task<IReadOnlyList<Ride>> HandleAsync(CancellationToken cancellationToken) =>
        rides.GetAllAsync(cancellationToken);
}
