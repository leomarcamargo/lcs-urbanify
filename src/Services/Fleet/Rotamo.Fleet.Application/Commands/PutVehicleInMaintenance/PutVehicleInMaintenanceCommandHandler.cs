using Mediator;
using Rotamo.Domain.Core.Exceptions;
using Rotamo.Fleet.Application.Dtos;
using Rotamo.Fleet.Application.Mappings;
using Rotamo.Fleet.Domain.Abstractions;
using Rotamo.Fleet.Domain.Entities;

namespace Rotamo.Fleet.Application.Commands.PutVehicleInMaintenance;

/// <summary>Handles <see cref="PutVehicleInMaintenanceCommand"/>.</summary>
/// <param name="vehicleRepository">The vehicle repository.</param>
public sealed class PutVehicleInMaintenanceCommandHandler(IVehicleRepository vehicleRepository)
    : IRequestHandler<PutVehicleInMaintenanceCommand, VehicleDto>
{
    /// <inheritdoc />
    public async ValueTask<VehicleDto> Handle(
        PutVehicleInMaintenanceCommand request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var vehicle = await vehicleRepository.FindForUpdateAsync(request.Id, cancellationToken)
            ?? throw new EntityNotFoundException(nameof(Vehicle), request.Id);

        vehicle.PutInMaintenance();
        await vehicleRepository.SaveChangesAsync(cancellationToken);

        return vehicle.ToDto();
    }
}
