using Mediator;
using Rotamo.Domain.Core.Exceptions;
using Rotamo.Rides.Application.Dtos;
using Rotamo.Rides.Application.Mappings;
using Rotamo.Rides.Domain.Abstractions;
using Rotamo.Rides.Domain.Entities;

namespace Rotamo.Rides.Application.Queries.GetRideById;

/// <summary>Handles <see cref="GetRideByIdQuery"/>.</summary>
/// <param name="rides">The ride repository.</param>
public sealed class GetRideByIdQueryHandler(IRideRepository rides)
    : IRequestHandler<GetRideByIdQuery, RideDto>
{
    /// <inheritdoc />
    public async ValueTask<RideDto> Handle(
        GetRideByIdQuery request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var ride = await rides.FindByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw new EntityNotFoundException(nameof(Ride), request.Id);

        return ride.ToDto();
    }
}
