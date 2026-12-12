using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Json;

namespace Rotamo.Rides.Tests.Fakes;

/// <summary>Stands in for the Fleet service at the HTTP level, so the real client of Rides is exercised.</summary>
public sealed class FakeFleetHandler : HttpMessageHandler
{
    private readonly ConcurrentDictionary<Guid, string> _statuses = new();

    /// <summary>Gets or sets what runs when Fleet receives a request, to make something happen mid-flight.</summary>
    public Action? OnRequest { get; set; }

    public Guid AddVehicle(string status = "Available")
    {
        var id = Guid.CreateVersion7();
        _statuses[id] = status;
        return id;
    }

    public void RemoveVehicle(Guid id) => _statuses.TryRemove(id, out _);

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        OnRequest?.Invoke();

        // The routes Rides calls: GET /api/v1/vehicles/{id}/status and /api/v1/vehicles/{id}/telemetry/latest.
        var vehicleId = Guid.Parse(request.RequestUri!.Segments[4].TrimEnd('/'));
        var isTelemetry = request.RequestUri.AbsolutePath.EndsWith("/telemetry/latest", StringComparison.Ordinal);
        var response = _statuses.TryGetValue(vehicleId, out var status)
            ? new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = isTelemetry
                    ? JsonContent.Create(new { odometerKm = 1000m, energyPercent = 80 })
                    : JsonContent.Create(new { status }),
            }
            : new HttpResponseMessage(HttpStatusCode.NotFound);

        return Task.FromResult(response);
    }
}
