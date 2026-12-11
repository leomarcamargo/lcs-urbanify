using Mediator;
using Rotamo.Domain.Core.Exceptions;
using Rotamo.Fleet.Domain.Abstractions;
using Rotamo.Fleet.Domain.Entities;
using Rotamo.Fleet.Domain.Enums;

namespace Rotamo.Fleet.Application.Commands.ReleaseReservation;

/// <summary>Handles <see cref="ReleaseReservationCommand"/>.</summary>
/// <param name="vehicleRepository">The vehicle repository.</param>
public sealed class ReleaseReservationCommandHandler(IVehicleRepository vehicleRepository)
    : IRequestHandler<ReleaseReservationCommand, Unit>
{
    private const int Attempts = 3;

    /// <inheritdoc />
    public async ValueTask<Unit> Handle(
        ReleaseReservationCommand request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        for (var attempt = 0; attempt < Attempts; attempt++)
        {
            var vehicle = await vehicleRepository.FindForUpdateAsync(request.VehicleId, cancellationToken)
                ?? throw new EntityNotFoundException(nameof(Vehicle), request.VehicleId);

            var reservation = await vehicleRepository.FindReservationAsync(request.RideId, cancellationToken);
            if (reservation is null ||
                reservation.VehicleId != vehicle.Id ||
                reservation.Status is not (ReservationStatus.Active or ReservationStatus.Confirmed))
            {
                return Unit.Value;
            }

            reservation.Release();
            vehicle.Release(request.RideId);

            if (await vehicleRepository.TrySaveChangesAsync(cancellationToken))
                return Unit.Value;
        }

        throw new BusinessException($"Vehicle '{request.VehicleId}' kept changing. Try again");
    }
}
