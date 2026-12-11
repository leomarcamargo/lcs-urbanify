using Mediator;
using Rotamo.Domain.Core.Exceptions;
using Rotamo.Fleet.Application.Dtos;
using Rotamo.Fleet.Application.Mappings;
using Rotamo.Fleet.Domain.Abstractions;
using Rotamo.Fleet.Domain.Entities;

namespace Rotamo.Fleet.Application.Commands.UpdateVehicle;

/// <summary>Handles <see cref="UpdateVehicleCommand"/>.</summary>
/// <param name="vehicleRepository">The vehicle repository.</param>
public sealed class UpdateVehicleCommandHandler(IVehicleRepository vehicleRepository)
    : IRequestHandler<UpdateVehicleCommand, VehicleDto>
{
    /// <inheritdoc />
    public async ValueTask<VehicleDto> Handle(
        UpdateVehicleCommand request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var vehicle = await vehicleRepository.FindForUpdateAsync(request.Id, cancellationToken)
            ?? throw new EntityNotFoundException(nameof(Vehicle), request.Id);

        // The database compares plates without case, so a change of case alone is not another plate.
        var plateTaken = await vehicleRepository.PlateExistsAsync(request.Plate, cancellationToken);
        if (!string.Equals(vehicle.Plate, request.Plate, StringComparison.OrdinalIgnoreCase) && plateTaken)
            throw new BusinessException($"A vehicle with plate '{request.Plate}' already exists");

        vehicle.Update(request.Plate, request.Model, request.Category, request.EnergyType);
        await vehicleRepository.SaveChangesAsync(cancellationToken);

        return vehicle.ToDto();
    }
}
