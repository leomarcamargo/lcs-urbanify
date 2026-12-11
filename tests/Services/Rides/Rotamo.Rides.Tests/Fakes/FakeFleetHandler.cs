using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Json;

namespace Rotamo.Rides.Tests.Fakes;

/// <summary>Stands in for the Fleet service at the HTTP level, so the real client of Rides is exercised.</summary>
public sealed class FakeFleetHandler : HttpMessageHandler
{
    private readonly ConcurrentDictionary<Guid, string> _statuses = new();

    public Guid AddVehicle(string status = "Available")
    {
        var id = Guid.CreateVersion7();
        _statuses[id] = status;
        return id;
    }

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        // The only route Rides calls: GET /api/v1/vehicles/{id}/status.
        var vehicleId = Guid.Parse(request.RequestUri!.Segments[4].TrimEnd('/'));
        var response = _statuses.TryGetValue(vehicleId, out var status)
            ? new HttpResponseMessage(HttpStatusCode.OK) { Content = JsonContent.Create(new { status }) }
            : new HttpResponseMessage(HttpStatusCode.NotFound);

        return Task.FromResult(response);
    }
}
