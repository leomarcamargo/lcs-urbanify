using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using Rotamo.Rides.API.Clients.Dtos;
using Rotamo.Rides.Application.Abstractions;
using Rotamo.Rides.Application.Enums;
using Rotamo.Rides.Domain.Exceptions;

namespace Rotamo.Rides.API.Clients;

/// <summary>The HTTP implementation of <see cref="IFleetClient"/>.</summary>
/// <param name="httpClient">The client pointed at the Fleet service.</param>
internal sealed class FleetClient(HttpClient httpClient) : IFleetClient
{
    private static readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    /// <inheritdoc />
    public async Task<FleetVehicleStatus> GetVehicleStatusAsync(
        Guid vehicleId,
        CancellationToken cancellationToken)
    {
        using var response = await httpClient.GetAsync(StatusUri(vehicleId), cancellationToken).ConfigureAwait(false);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            throw new EntityNotFoundException("Vehicle", vehicleId);
        }

        response.EnsureSuccessStatusCode();
        var body = await response.Content
            .ReadFromJsonAsync<FleetVehicleStatusDto>(_jsonOptions, cancellationToken)
            .ConfigureAwait(false);

        return body?.Status ?? throw new InvalidOperationException("Fleet returned an empty vehicle status.");
    }

    /// <inheritdoc />
    public async Task UpdateVehicleStatusAsync(
        Guid vehicleId,
        FleetVehicleStatus status,
        CancellationToken cancellationToken)
    {
        using var response = await httpClient
            .PatchAsJsonAsync(StatusUri(vehicleId), new FleetVehicleStatusDto(status), _jsonOptions, cancellationToken)
            .ConfigureAwait(false);

        response.EnsureSuccessStatusCode();
    }

    private static Uri StatusUri(Guid vehicleId) => new($"/vehicles/{vehicleId}/status", UriKind.Relative);
}
