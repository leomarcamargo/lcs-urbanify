using Mediator;
using Rotamo.Rides.Application.Dtos;
using Rotamo.Rides.Application.Mappings;
using Rotamo.Rides.Domain.Abstractions;

namespace Rotamo.Rides.Application.Queries.GetAllRides;

/// <summary>Handles <see cref="GetAllRidesQuery"/>.</summary>
/// <param name="rides">The ride repository.</param>
public sealed class GetAllRidesQueryHandler(IRideRepository rides)
    : IRequestHandler<GetAllRidesQuery, IReadOnlyList<RideDto>>
{
    /// <inheritdoc />
    public async ValueTask<IReadOnlyList<RideDto>> Handle(
        GetAllRidesQuery request,
        CancellationToken cancellationToken)
    {
        var found = await rides.GetAllAsync(cancellationToken).ConfigureAwait(false);
        return [.. found.Select(ride => ride.ToDto())];
    }
}
