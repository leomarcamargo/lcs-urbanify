using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using Rotamo.Domain.Core.Exceptions;
using Rotamo.Rides.API.Clients.Dtos;
using Rotamo.Rides.Application.Abstractions;
using Rotamo.Rides.Application.Dtos;
using Rotamo.Rides.Application.Enums;

namespace Rotamo.Rides.API.Clients;

/// <summary>The HTTP implementation of <see cref="IFleetClient"/>.</summary>
/// <param name="httpClient">The client pointed at the Fleet service.</param>
internal sealed class FleetClient(HttpClient httpClient) : IFleetClient
{
    private static readonly JsonSerializerOptions _jsonSerializerOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    /// <inheritdoc />
    public async Task<FleetVehicleStatus> GetVehicleStatusAsync(
        Guid vehicleId,
        CancellationToken cancellationToken)
    {
        using var response = await httpClient.GetAsync(StatusUri(vehicleId), cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
            throw new EntityNotFoundException("Vehicle", vehicleId);

        response.EnsureSuccessStatusCode();
        var body = await response.Content
            .ReadFromJsonAsync<FleetVehicleStatusDto>(_jsonSerializerOptions, cancellationToken);

        return body?.Status ?? throw new InvalidOperationException("Fleet returned an empty vehicle status.");
    }

    /// <inheritdoc />
    public async Task<FleetTelemetryDto> GetLatestTelemetryAsync(
        Guid vehicleId,
        CancellationToken cancellationToken)
    {
        var uri = new Uri($"/api/v1/vehicles/{vehicleId}/telemetry/latest", UriKind.Relative);
        using var response = await httpClient.GetAsync(uri, cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
            throw new EntityNotFoundException("Vehicle", vehicleId);

        response.EnsureSuccessStatusCode();
        var body = await response.Content
            .ReadFromJsonAsync<FleetTelemetryDto>(_jsonSerializerOptions, cancellationToken);

        return body ?? throw new InvalidOperationException("Fleet returned an empty telemetry reading.");
    }

    private static Uri StatusUri(Guid vehicleId) => new($"/api/v1/vehicles/{vehicleId}/status", UriKind.Relative);
}
