using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Rotamo.Fleet.Tests.Fixtures;
using Shouldly;

namespace Rotamo.Fleet.Tests.Endpoints;

public sealed class VehicleEndpointTests(FleetApiFactory factory) : IClassFixture<FleetApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Creating_a_vehicle_returns_201_and_it_can_be_read_back()
    {
        var response = await _client.PostAsJsonAsync("/vehicles", new { plate = NewPlate(), status = "Available" }, Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        var created = await response.Content.ReadFromJsonAsync<JsonElement>(Cancellation);
        var id = created.GetProperty("id").GetGuid();
        response.Headers.Location!.ToString().ShouldBe($"/vehicles/{id}");

        var read = await _client.GetFromJsonAsync<JsonElement>($"/vehicles/{id}", Cancellation);
        read.GetProperty("plate").GetString().ShouldBe(created.GetProperty("plate").GetString());
        read.GetProperty("status").GetString().ShouldBe("Available");

        var list = await _client.GetFromJsonAsync<JsonElement>("/vehicles", Cancellation);
        list.EnumerateArray().ShouldContain(vehicle => vehicle.GetProperty("id").GetGuid() == id);
    }

    [Fact]
    public async Task Creating_a_vehicle_with_a_registered_plate_returns_409()
    {
        var request = new { plate = NewPlate(), status = "Available" };
        (await _client.PostAsJsonAsync("/vehicles", request, Cancellation)).EnsureSuccessStatusCode();

        var response = await _client.PostAsJsonAsync("/vehicles", request, Cancellation);

        await ShouldBeProblemAsync(response, HttpStatusCode.Conflict);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("ABCDEFGHIJKLMNOP")]
    public async Task Creating_a_vehicle_with_an_invalid_plate_returns_400(string? plate)
    {
        var response = await _client.PostAsJsonAsync("/vehicles", new { plate, status = "Available" }, Cancellation);

        await ShouldBeInvalidAsync(response, "plate");
    }

    [Fact]
    public async Task Creating_a_vehicle_with_an_unknown_status_returns_400()
    {
        var response = await _client.PostAsJsonAsync("/vehicles", new { plate = NewPlate(), status = 99 }, Cancellation);

        await ShouldBeInvalidAsync(response, "status");
    }

    [Fact]
    public async Task Updating_to_an_unknown_status_returns_400()
    {
        var response = await _client.PatchAsJsonAsync($"/vehicles/{Guid.NewGuid()}/status", new { status = 99 }, Cancellation);

        await ShouldBeInvalidAsync(response, "status");
    }

    [Fact]
    public async Task Updating_the_status_changes_it()
    {
        var created = await _client.PostAsJsonAsync("/vehicles", new { plate = NewPlate(), status = "Available" }, Cancellation);
        var id = (await created.Content.ReadFromJsonAsync<JsonElement>(Cancellation)).GetProperty("id").GetGuid();

        var response = await _client.PatchAsJsonAsync($"/vehicles/{id}/status", new { status = "OutOfService" }, Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var status = await _client.GetFromJsonAsync<JsonElement>($"/vehicles/{id}/status", Cancellation);
        status.GetProperty("status").GetString().ShouldBe("OutOfService");
    }

    [Theory]
    [InlineData("/vehicles/{0}")]
    [InlineData("/vehicles/{0}/status")]
    public async Task Reading_a_missing_vehicle_returns_404(string route)
    {
        var response = await _client.GetAsync(string.Format(null, route, Guid.NewGuid()), Cancellation);

        await ShouldBeProblemAsync(response, HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Updating_the_status_of_a_missing_vehicle_returns_404()
    {
        var response = await _client.PatchAsJsonAsync($"/vehicles/{Guid.NewGuid()}/status", new { status = "Available" }, Cancellation);

        await ShouldBeProblemAsync(response, HttpStatusCode.NotFound);
    }

    private static string NewPlate() => Guid.NewGuid().ToString("N")[..10];

    private static async Task ShouldBeInvalidAsync(
        HttpResponseMessage response,
        string field)
    {
        var problem = await ShouldBeProblemAsync(response, HttpStatusCode.BadRequest);
        problem.GetProperty("errors").TryGetProperty(field, out _).ShouldBeTrue();
    }

    private static async Task<JsonElement> ShouldBeProblemAsync(
        HttpResponseMessage response,
        HttpStatusCode status)
    {
        response.StatusCode.ShouldBe(status);
        response.Content.Headers.ContentType!.MediaType.ShouldBe("application/problem+json");
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>(Cancellation);
        problem.GetProperty("status").GetInt32().ShouldBe((int)status);
        return problem;
    }
}
