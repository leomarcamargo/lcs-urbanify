using Mediator;
using Rotamo.Domain.Core.Exceptions;
using Rotamo.Fleet.Domain.Abstractions;
using Rotamo.Fleet.Domain.Entities;

namespace Rotamo.Fleet.Application.Queries.GetVehicleStatus;

/// <summary>Handles <see cref="GetVehicleStatusQuery"/>.</summary>
/// <param name="vehicleRepository">The vehicle repository.</param>
public sealed class GetVehicleStatusQueryHandler(IVehicleRepository vehicleRepository)
    : IRequestHandler<GetVehicleStatusQuery, GetVehicleStatusResult>
{
    /// <inheritdoc />
    public async ValueTask<GetVehicleStatusResult> Handle(
        GetVehicleStatusQuery request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var vehicle = await vehicleRepository.FindByIdAsync(request.Id, cancellationToken)
            ?? throw new EntityNotFoundException(nameof(Vehicle), request.Id);

        return new GetVehicleStatusResult(vehicle.Status);
    }
}
