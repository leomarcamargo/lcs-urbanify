using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Medallion.Threading;
using Microsoft.Extensions.DependencyInjection;
using Rotamo.Rides.Application.Commands.StartRide;
using Rotamo.Rides.Tests.Fixtures;
using Shouldly;

namespace Rotamo.Rides.Tests.Endpoints;

public sealed class RideEndpointTests(RidesApiFactory factory) : IClassFixture<RidesApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Starting_a_ride_returns_201_and_marks_the_vehicle_in_ride()
    {
        var vehicleId = factory.Fleet.AddVehicle();

        var response = await StartAsync(vehicleId);

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        var created = await response.Content.ReadFromJsonAsync<JsonElement>(Cancellation);
        var id = created.GetProperty("id").GetGuid();
        response.Headers.Location!.ToString().ShouldBe($"/rides/{id}");
        factory.Fleet.StatusOf(vehicleId).ShouldBe("InRide");

        var read = await _client.GetFromJsonAsync<JsonElement>($"/rides/{id}", Cancellation);
        read.GetProperty("status").GetString().ShouldBe("Started");

        var all = await _client.GetFromJsonAsync<JsonElement>("/rides", Cancellation);
        all.EnumerateArray().ShouldContain(ride => ride.GetProperty("id").GetGuid() == id);

        var ofVehicle = await _client.GetFromJsonAsync<JsonElement>($"/rides/vehicle/{vehicleId}", Cancellation);
        ofVehicle.EnumerateArray().Select(ride => ride.GetProperty("id").GetGuid()).ShouldBe([id]);
    }

    [Theory]
    [InlineData("finish", "Finished")]
    [InlineData("cancel", "Cancelled")]
    public async Task Ending_a_ride_frees_the_vehicle_and_cannot_be_repeated(
        string action,
        string status)
    {
        var vehicleId = factory.Fleet.AddVehicle();
        var started = await (await StartAsync(vehicleId)).Content.ReadFromJsonAsync<JsonElement>(Cancellation);
        var route = $"/rides/{started.GetProperty("id").GetGuid()}/{action}";

        var response = await _client.PatchAsync(route, content: null, Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var ended = await response.Content.ReadFromJsonAsync<JsonElement>(Cancellation);
        ended.GetProperty("status").GetString().ShouldBe(status);
        ended.GetProperty("finishedAt").ValueKind.ShouldNotBe(JsonValueKind.Null);
        factory.Fleet.StatusOf(vehicleId).ShouldBe("Available");

        await ShouldBeProblemAsync(await _client.PatchAsync(route, content: null, Cancellation), HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Starting_a_ride_on_an_unavailable_vehicle_returns_409()
    {
        var response = await StartAsync(factory.Fleet.AddVehicle("OutOfService"));

        await ShouldBeProblemAsync(response, HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Starting_a_ride_while_the_vehicle_is_locked_returns_409()
    {
        var vehicleId = factory.Fleet.AddVehicle();
        var locks = factory.Services.GetRequiredService<IDistributedLockProvider>();
        await using var held = await locks.AcquireLockAsync(StartRideCommandHandler.LockNameFor(vehicleId), cancellationToken: Cancellation);

        var response = await StartAsync(vehicleId);

        await ShouldBeProblemAsync(response, HttpStatusCode.Conflict);
        factory.Fleet.StatusOf(vehicleId).ShouldBe("Available");
    }

    [Fact]
    public async Task Starting_a_ride_on_a_missing_vehicle_returns_404()
    {
        await ShouldBeProblemAsync(await StartAsync(Guid.NewGuid()), HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Starting_a_ride_without_a_vehicle_returns_400_with_the_field()
    {
        var response = await _client.PostAsJsonAsync("/rides", new { }, Cancellation);

        var problem = await ShouldBeProblemAsync(response, HttpStatusCode.BadRequest);
        // In English even on a machine with another culture.
        problem.GetProperty("errors").GetProperty("vehicleId")[0].GetString().ShouldBe("'Vehicle Id' must not be empty.");
    }

    [Fact]
    public async Task Reading_a_missing_ride_returns_404()
    {
        var response = await _client.GetAsync($"/rides/{Guid.NewGuid()}", Cancellation);

        await ShouldBeProblemAsync(response, HttpStatusCode.NotFound);
    }

    [Theory]
    [InlineData("finish")]
    [InlineData("cancel")]
    public async Task Ending_a_missing_ride_returns_404(string action)
    {
        var response = await _client.PatchAsync($"/rides/{Guid.NewGuid()}/{action}", content: null, Cancellation);

        await ShouldBeProblemAsync(response, HttpStatusCode.NotFound);
    }

    private Task<HttpResponseMessage> StartAsync(Guid vehicleId) =>
        _client.PostAsJsonAsync("/rides", new { vehicleId }, Cancellation);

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
