using Mediator;
using Rotamo.Domain.Core.Exceptions;
using Rotamo.Fleet.Domain.Abstractions;
using Rotamo.Fleet.Domain.Entities;

namespace Rotamo.Fleet.Application.Commands.UpdateVehicleStatus;

/// <summary>Handles <see cref="UpdateVehicleStatusCommand"/>.</summary>
/// <param name="vehicles">The vehicle repository.</param>
public sealed class UpdateVehicleStatusCommandHandler(IVehicleRepository vehicles)
    : IRequestHandler<UpdateVehicleStatusCommand>
{
    /// <inheritdoc />
    public async ValueTask<Unit> Handle(
        UpdateVehicleStatusCommand request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var vehicle = await vehicles.FindByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw new EntityNotFoundException(nameof(Vehicle), request.Id);

        vehicle.Status = request.Status;
        await vehicles.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return Unit.Value;
    }
}
