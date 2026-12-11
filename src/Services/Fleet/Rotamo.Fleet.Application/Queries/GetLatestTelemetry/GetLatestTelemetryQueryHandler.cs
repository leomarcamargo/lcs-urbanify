using Mediator;
using Rotamo.Domain.Core.Exceptions;
using Rotamo.Fleet.Application.Dtos;
using Rotamo.Fleet.Domain.Abstractions;
using Rotamo.Fleet.Domain.Entities;

namespace Rotamo.Fleet.Application.Queries.GetLatestTelemetry;

/// <summary>
/// Handles <see cref="GetLatestTelemetryQuery"/>. Provisional: every vehicle reports the same values until the
/// telemetry ingestion exists.
/// </summary>
/// <param name="vehicleRepository">The vehicle repository.</param>
/// <param name="timeProvider">The clock.</param>
public sealed class GetLatestTelemetryQueryHandler(
    IVehicleRepository vehicleRepository,
    TimeProvider timeProvider)
    : IRequestHandler<GetLatestTelemetryQuery, TelemetryDto>
{
    private const decimal OdometerKm = 1000m;
    private const int EnergyPercent = 80;

    /// <inheritdoc />
    public async ValueTask<TelemetryDto> Handle(
        GetLatestTelemetryQuery request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (!await vehicleRepository.ExistsAsync(request.VehicleId, cancellationToken))
            throw new EntityNotFoundException(nameof(Vehicle), request.VehicleId);

        return new TelemetryDto(request.VehicleId, OdometerKm, EnergyPercent, timeProvider.GetUtcNow());
    }
}
