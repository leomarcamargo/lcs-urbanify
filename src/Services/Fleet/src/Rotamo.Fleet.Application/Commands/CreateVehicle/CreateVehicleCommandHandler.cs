using Mediator;
using Rotamo.Domain.Core.Exceptions;
using Rotamo.Fleet.Application.Dtos;
using Rotamo.Fleet.Application.Mappings;
using Rotamo.Fleet.Domain.Abstractions;
using Rotamo.Fleet.Domain.Entities;

namespace Rotamo.Fleet.Application.Commands.CreateVehicle;

/// <summary>Handles <see cref="CreateVehicleCommand"/>.</summary>
/// <param name="vehicles">The vehicle repository.</param>
public sealed class CreateVehicleCommandHandler(IVehicleRepository vehicles)
    : IRequestHandler<CreateVehicleCommand, VehicleDto>
{
    /// <inheritdoc />
    public async ValueTask<VehicleDto> Handle(
        CreateVehicleCommand request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (await vehicles.PlateExistsAsync(request.Plate, cancellationToken).ConfigureAwait(false))
        {
            throw new BusinessException($"A vehicle with plate '{request.Plate}' already exists");
        }

        var vehicle = new Vehicle
        {
            Id = Guid.CreateVersion7(),
            Plate = request.Plate,
            Status = request.Status,
        };

        await vehicles.AddAsync(vehicle, cancellationToken).ConfigureAwait(false);
        return vehicle.ToDto();
    }
}
