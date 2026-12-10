using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Rotamo.Rides.Tests.Fakes;

/// <summary>Stands in for the Fleet service at the HTTP level, so the real client of Rides is exercised.</summary>
public sealed class FakeFleetHandler : HttpMessageHandler
{
    private readonly ConcurrentDictionary<Guid, string> _statuses = new();

    public Guid AddVehicle(string status = "Available")
    {
        var id = Guid.NewGuid();
        _statuses[id] = status;
        return id;
    }

    public string StatusOf(Guid vehicleId) => _statuses[vehicleId];

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        // The only route Rides calls: /vehicles/{id}/status.
        var vehicleId = Guid.Parse(request.RequestUri!.Segments[2].TrimEnd('/'));
        if (!_statuses.TryGetValue(vehicleId, out var status))
        {
            return new HttpResponseMessage(HttpStatusCode.NotFound);
        }

        if (request.Method == HttpMethod.Patch)
        {
            var body = await request.Content!.ReadFromJsonAsync<JsonElement>(cancellationToken);
            _statuses[vehicleId] = body.GetProperty("status").GetString()!;
            return new HttpResponseMessage(HttpStatusCode.OK);
        }

        return new HttpResponseMessage(HttpStatusCode.OK) { Content = JsonContent.Create(new { status }) };
    }
}
