using Mediator;
using Rotamo.Domain.Core.Exceptions;
using Rotamo.Fleet.Application.Dtos;
using Rotamo.Fleet.Application.Mappings;
using Rotamo.Fleet.Domain.Abstractions;
using Rotamo.Fleet.Domain.Entities;

namespace Rotamo.Fleet.Application.Commands.CreateVehicle;

/// <summary>Handles <see cref="CreateVehicleCommand"/>.</summary>
/// <param name="vehicleRepository">The vehicle repository.</param>
public sealed class CreateVehicleCommandHandler(IVehicleRepository vehicleRepository)
    : IRequestHandler<CreateVehicleCommand, VehicleDto>
{
    /// <inheritdoc />
    public async ValueTask<VehicleDto> Handle(
        CreateVehicleCommand request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (await vehicleRepository.PlateExistsAsync(request.Plate, cancellationToken))
            throw new BusinessException($"A vehicle with plate '{request.Plate}' already exists");

        var vehicle = Vehicle.Create(request.Plate, request.Model, request.Category, request.EnergyType);
        vehicleRepository.Add(vehicle);
        await vehicleRepository.SaveChangesAsync(cancellationToken);

        return vehicle.ToDto();
    }
}
