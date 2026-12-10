using Rotamo.Rides.Domain.Abstractions;
using Rotamo.Rides.Domain.Entities;
using Rotamo.Rides.Domain.Exceptions;

namespace Rotamo.Rides.Application.Handlers;

/// <summary>Reads one ride.</summary>
/// <param name="rides">The ride repository.</param>
public sealed class GetRideHandler(IRideRepository rides)
{
    /// <summary>Runs the use case.</summary>
    /// <param name="id">The ride identifier.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The ride.</returns>
    /// <exception cref="EntityNotFoundException">The ride does not exist.</exception>
    public async Task<Ride> HandleAsync(
        Guid id,
        CancellationToken cancellationToken) =>
        await rides.FindByIdAsync(id, cancellationToken).ConfigureAwait(false)
        ?? throw new EntityNotFoundException(nameof(Ride), id);
}
