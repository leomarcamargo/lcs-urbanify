using Mediator;
using Rotamo.Rides.Application.Dtos;
using Rotamo.Rides.Application.Mappings;
using Rotamo.Rides.Domain.Abstractions;

namespace Rotamo.Rides.Application.Queries.GetAllRides;

/// <summary>Handles <see cref="GetAllRidesQuery"/>.</summary>
/// <param name="rideRepository">The ride repository.</param>
public sealed class GetAllRidesQueryHandler(IRideRepository rideRepository)
    : IRequestHandler<GetAllRidesQuery, IReadOnlyList<RideDto>>
{
    /// <inheritdoc />
    public async ValueTask<IReadOnlyList<RideDto>> Handle(
        GetAllRidesQuery request,
        CancellationToken cancellationToken)
    {
        var found = await rideRepository.GetAllAsync(cancellationToken);
        return [.. found.Select(ride => ride.ToDto())];
    }
}
