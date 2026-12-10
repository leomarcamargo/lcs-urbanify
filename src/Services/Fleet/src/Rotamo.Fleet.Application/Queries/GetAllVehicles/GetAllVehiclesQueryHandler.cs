using Mediator;
using Rotamo.Fleet.Application.Dtos;
using Rotamo.Fleet.Application.Mappings;
using Rotamo.Fleet.Domain.Abstractions;

namespace Rotamo.Fleet.Application.Queries.GetAllVehicles;

/// <summary>Handles <see cref="GetAllVehiclesQuery"/>.</summary>
/// <param name="vehicles">The vehicle repository.</param>
public sealed class GetAllVehiclesQueryHandler(IVehicleRepository vehicles)
    : IRequestHandler<GetAllVehiclesQuery, IReadOnlyList<VehicleDto>>
{
    /// <inheritdoc />
    public async ValueTask<IReadOnlyList<VehicleDto>> Handle(
        GetAllVehiclesQuery request,
        CancellationToken cancellationToken)
    {
        var all = await vehicles.GetAllAsync(cancellationToken).ConfigureAwait(false);
        return [.. all.Select(vehicle => vehicle.ToDto())];
    }
}
