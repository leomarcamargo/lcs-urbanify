using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Medallion.Threading;
using Microsoft.Extensions.DependencyInjection;
using Rotamo.Rides.Application.Commands.StartRide;
using Rotamo.Rides.Tests.Fixtures;
using Shouldly;

namespace Rotamo.Rides.Tests.Endpoints;

public sealed class RideEndpointTests(RidesApiFactory ridesApiFactory) : IClassFixture<RidesApiFactory>
{
    private readonly HttpClient _httpClient = ridesApiFactory.CreateClient();

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    [Fact]
    public async Task StartRide_WhenTheVehicleIsAvailable_ShouldReturnCreatedAndBeReadable()
    {
        var vehicleId = ridesApiFactory.FleetHandler.AddVehicle();

        var response = await StartAsync(vehicleId);

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        var created = await response.Content.ReadFromJsonAsync<JsonElement>(Cancellation);
        var id = created.GetProperty("id").GetGuid();
        response.Headers.Location!.ToString().ShouldBe($"/rides/{id}");

        var read = await _httpClient.GetFromJsonAsync<JsonElement>($"/rides/{id}", Cancellation);
        read.GetProperty("status").GetString().ShouldBe("Started");

        var all = await _httpClient.GetFromJsonAsync<JsonElement>("/rides", Cancellation);
        all.EnumerateArray().ShouldContain(ride => ride.GetProperty("id").GetGuid() == id);

        var ofVehicle = await _httpClient.GetFromJsonAsync<JsonElement>($"/rides/vehicle/{vehicleId}", Cancellation);
        ofVehicle.EnumerateArray().Select(ride => ride.GetProperty("id").GetGuid()).ShouldBe([id]);
    }

    [Fact]
    public async Task StartRide_WhenTheVehicleHasARideInProgress_ShouldReturnConflict()
    {
        var vehicleId = ridesApiFactory.FleetHandler.AddVehicle();
        (await StartAsync(vehicleId)).EnsureSuccessStatusCode();

        var response = await StartAsync(vehicleId);

        await ShouldBeProblemAsync(response, HttpStatusCode.Conflict);
    }

    [Fact]
    public Task FinishRide_WhenTheRideIsStarted_ShouldFreeTheVehicleAndRejectARepeat() =>
        AssertEndsRideOnceAsync("finish", "Finished");

    [Fact]
    public Task CancelRide_WhenTheRideIsStarted_ShouldFreeTheVehicleAndRejectARepeat() =>
        AssertEndsRideOnceAsync("cancel", "Cancelled");

    private async Task AssertEndsRideOnceAsync(
        string action,
        string status)
    {
        var vehicleId = ridesApiFactory.FleetHandler.AddVehicle();
        var started = await (await StartAsync(vehicleId)).Content.ReadFromJsonAsync<JsonElement>(Cancellation);
        var route = $"/rides/{started.GetProperty("id").GetGuid()}/{action}";

        var response = await _httpClient.PatchAsync(route, content: null, Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var ended = await response.Content.ReadFromJsonAsync<JsonElement>(Cancellation);
        ended.GetProperty("status").GetString().ShouldBe(status);
        ended.GetProperty("finishedAt").ValueKind.ShouldNotBe(JsonValueKind.Null);

        await ShouldBeProblemAsync(await _httpClient.PatchAsync(route, content: null, Cancellation), HttpStatusCode.Conflict);

        // The ride no longer holds the vehicle.
        (await StartAsync(vehicleId)).StatusCode.ShouldBe(HttpStatusCode.Created);
    }

    [Fact]
    public async Task StartRide_WhenTheVehicleIsUnavailable_ShouldReturnConflict()
    {
        var response = await StartAsync(ridesApiFactory.FleetHandler.AddVehicle("Maintenance"));

        await ShouldBeProblemAsync(response, HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task StartRide_WhenTheVehicleIsLocked_ShouldReturnConflict()
    {
        var vehicleId = ridesApiFactory.FleetHandler.AddVehicle();
        var distributedLockProvider = ridesApiFactory.Services.GetRequiredService<IDistributedLockProvider>();
        await using var held = await distributedLockProvider.AcquireLockAsync(StartRideCommandHandler.LockNameFor(vehicleId), cancellationToken: Cancellation);

        var response = await StartAsync(vehicleId);

        await ShouldBeProblemAsync(response, HttpStatusCode.Conflict);
        var ofVehicle = await _httpClient.GetFromJsonAsync<JsonElement>($"/rides/vehicle/{vehicleId}", Cancellation);
        ofVehicle.GetArrayLength().ShouldBe(0);
    }

    [Fact]
    public async Task StartRide_WhenTheVehicleDoesNotExist_ShouldReturnNotFound()
    {
        await ShouldBeProblemAsync(await StartAsync(Guid.NewGuid()), HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task StartRide_WhenNoVehicleIsGiven_ShouldReturnBadRequestWithTheField()
    {
        var response = await _httpClient.PostAsJsonAsync("/rides", new { }, Cancellation);

        var problem = await ShouldBeProblemAsync(response, HttpStatusCode.BadRequest);
        // In English even on a machine with another culture.
        problem.GetProperty("errors").GetProperty("vehicleId")[0].GetString().ShouldBe("'Vehicle Id' must not be empty.");
    }

    [Fact]
    public async Task GetRideById_WhenTheRideDoesNotExist_ShouldReturnNotFound()
    {
        var response = await _httpClient.GetAsync($"/rides/{Guid.NewGuid()}", Cancellation);

        await ShouldBeProblemAsync(response, HttpStatusCode.NotFound);
    }

    [Fact]
    public Task FinishRide_WhenTheRideDoesNotExist_ShouldReturnNotFound() => AssertMissingRideAsync("finish");

    [Fact]
    public Task CancelRide_WhenTheRideDoesNotExist_ShouldReturnNotFound() => AssertMissingRideAsync("cancel");

    private async Task AssertMissingRideAsync(string action)
    {
        var response = await _httpClient.PatchAsync($"/rides/{Guid.NewGuid()}/{action}", content: null, Cancellation);

        await ShouldBeProblemAsync(response, HttpStatusCode.NotFound);
    }

    private Task<HttpResponseMessage> StartAsync(Guid vehicleId) =>
        _httpClient.PostAsJsonAsync("/rides", new { vehicleId }, Cancellation);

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
