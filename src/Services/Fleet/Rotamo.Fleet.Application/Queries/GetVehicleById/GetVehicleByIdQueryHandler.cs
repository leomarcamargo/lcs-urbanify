using Mediator;
using Rotamo.Domain.Core.Exceptions;
using Rotamo.Fleet.Application.Dtos;
using Rotamo.Fleet.Application.Mappings;
using Rotamo.Fleet.Domain.Abstractions;
using Rotamo.Fleet.Domain.Entities;

namespace Rotamo.Fleet.Application.Queries.GetVehicleById;

/// <summary>Handles <see cref="GetVehicleByIdQuery"/>.</summary>
/// <param name="vehicleRepository">The vehicle repository.</param>
public sealed class GetVehicleByIdQueryHandler(IVehicleRepository vehicleRepository)
    : IRequestHandler<GetVehicleByIdQuery, VehicleDto>
{
    /// <inheritdoc />
    public async ValueTask<VehicleDto> Handle(
        GetVehicleByIdQuery request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var vehicle = await vehicleRepository.FindByIdAsync(request.Id, cancellationToken)
            ?? throw new EntityNotFoundException(nameof(Vehicle), request.Id);

        return vehicle.ToDto();
    }
}
