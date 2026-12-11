using Mediator;
using Rotamo.Application.Core.Pagination;
using Rotamo.Fleet.Application.Dtos;
using Rotamo.Fleet.Application.Mappings;
using Rotamo.Fleet.Domain.Abstractions;

namespace Rotamo.Fleet.Application.Queries.ListVehicles;

/// <summary>Handles <see cref="ListVehiclesQuery"/>.</summary>
/// <param name="vehicleRepository">The vehicle repository.</param>
public sealed class ListVehiclesQueryHandler(IVehicleRepository vehicleRepository)
    : IRequestHandler<ListVehiclesQuery, PagedResult<VehicleDto>>
{
    /// <inheritdoc />
    public async ValueTask<PagedResult<VehicleDto>> Handle(
        ListVehiclesQuery request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var (items, totalCount) = await vehicleRepository.ListAsync(
            request.Status,
            request.Category,
            request.EnergyType,
            (request.Page - 1) * request.PageSize,
            request.PageSize,
            cancellationToken);

        return new PagedResult<VehicleDto>(
            [.. items.Select(vehicle => vehicle.ToDto())],
            request.Page,
            request.PageSize,
            totalCount);
    }
}
