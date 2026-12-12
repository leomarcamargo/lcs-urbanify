using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Medallion.Threading;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Rotamo.Rides.Application.Locking;
using Rotamo.Rides.Tests.Fakes;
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
        read.GetProperty("status").GetString().ShouldBe("InProgress");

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

        var response = await PatchAsync(route);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var ended = await response.Content.ReadFromJsonAsync<JsonElement>(Cancellation);
        ended.GetProperty("status").GetString().ShouldBe(status);
        ended.GetProperty("finishedAt").ValueKind.ShouldNotBe(JsonValueKind.Null);
        if (action == "finish")
        {
            // The readings come from the telemetry of Fleet, not from the request.
            ended.GetProperty("odometerKm").GetDecimal().ShouldBe(1000m);
            ended.GetProperty("energyPercent").GetInt32().ShouldBe(80);
        }

        await ShouldBeProblemAsync(await PatchAsync(route), HttpStatusCode.Conflict);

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
        await using var held = await distributedLockProvider.AcquireLockAsync(RideStartLock.VehicleLockName(vehicleId), cancellationToken: Cancellation);

        var response = await StartAsync(vehicleId);

        await ShouldBeProblemAsync(response, HttpStatusCode.Conflict);
        var ofVehicle = await _httpClient.GetFromJsonAsync<JsonElement>($"/rides/vehicle/{vehicleId}", Cancellation);
        ofVehicle.GetArrayLength().ShouldBe(0);
    }

    [Fact]
    public async Task StartRide_WhenTheRiderIsLocked_ShouldReturnConflict()
    {
        var vehicleId = ridesApiFactory.FleetHandler.AddVehicle();
        var riderId = Guid.NewGuid();
        var distributedLockProvider = ridesApiFactory.Services.GetRequiredService<IDistributedLockProvider>();
        await using var held = await distributedLockProvider.AcquireLockAsync(RideStartLock.RiderLockName(riderId), cancellationToken: Cancellation);

        var response = await StartAsync(vehicleId, riderId);

        await ShouldBeProblemAsync(response, HttpStatusCode.Conflict);
        var ofVehicle = await _httpClient.GetFromJsonAsync<JsonElement>($"/rides/vehicle/{vehicleId}", Cancellation);
        ofVehicle.GetArrayLength().ShouldBe(0);
        // The vehicle lock taken first was released again.
        await using var vehicleLock = await distributedLockProvider.TryAcquireLockAsync(RideStartLock.VehicleLockName(vehicleId), cancellationToken: Cancellation);
        vehicleLock.ShouldNotBeNull();
    }

    [Fact]
    public async Task StartRide_WhenALockIsAlreadyLost_ShouldReturnConflictAndCreateNoRide()
    {
        var fakeDistributedLockProvider = new FakeDistributedLockProvider();
        // The handle already reports a lost lock, as if it expired right after being acquired.
        fakeDistributedLockProvider.LoseOnAcquire = true;
        using var factory = ridesApiFactory.WithWebHostBuilder(builder =>
            builder.ConfigureTestServices(services => services.AddSingleton<IDistributedLockProvider>(fakeDistributedLockProvider)));
        using var client = factory.CreateClient();
        var vehicleId = ridesApiFactory.FleetHandler.AddVehicle();
        using var request = new HttpRequestMessage(HttpMethod.Post, "/rides")
        {
            Content = JsonContent.Create(new { vehicleId }),
        };
        request.Headers.Add("X-Rider-Id", Guid.NewGuid().ToString());

        var response = await client.SendAsync(request, Cancellation);

        await ShouldBeProblemAsync(response, HttpStatusCode.Conflict);
        var ofVehicle = await _httpClient.GetFromJsonAsync<JsonElement>($"/rides/vehicle/{vehicleId}", Cancellation);
        ofVehicle.GetArrayLength().ShouldBe(0);
    }

    [Fact]
    public async Task StartRide_WhenALockIsLostWhileFleetIsBeingCalled_ShouldReturnConflictAndCreateNoRide()
    {
        var fakeDistributedLockProvider = new FakeDistributedLockProvider();
        using var factory = ridesApiFactory.WithWebHostBuilder(builder =>
            builder.ConfigureTestServices(services => services.AddSingleton<IDistributedLockProvider>(fakeDistributedLockProvider)));
        using var client = factory.CreateClient();
        var vehicleId = ridesApiFactory.FleetHandler.AddVehicle();
        // The vehicle lock is lost while the call to Fleet is in flight.
        ridesApiFactory.FleetHandler.OnRequest = () => fakeDistributedLockProvider.Handles[0].Lose();
        using var request = new HttpRequestMessage(HttpMethod.Post, "/rides")
        {
            Content = JsonContent.Create(new { vehicleId }),
        };
        request.Headers.Add("X-Rider-Id", Guid.NewGuid().ToString());

        try
        {
            var response = await client.SendAsync(request, Cancellation);

            await ShouldBeProblemAsync(response, HttpStatusCode.Conflict);
        }
        finally
        {
            ridesApiFactory.FleetHandler.OnRequest = null;
        }

        var ofVehicle = await _httpClient.GetFromJsonAsync<JsonElement>($"/rides/vehicle/{vehicleId}", Cancellation);
        ofVehicle.GetArrayLength().ShouldBe(0);
    }

    [Fact]
    public async Task StartRide_WhenTheVehicleDoesNotExist_ShouldReturnNotFound() => await ShouldBeProblemAsync(await StartAsync(Guid.NewGuid()), HttpStatusCode.NotFound);

    [Fact]
    public async Task StartRide_WhenNoVehicleIsGiven_ShouldReturnBadRequestWithTheField()
    {
        var response = await StartAsync(Guid.Empty);

        var problem = await ShouldBeProblemAsync(response, HttpStatusCode.BadRequest);
        // In English even on a machine with another culture.
        problem.GetProperty("errors").GetProperty("vehicleId")[0].GetString().ShouldBe("'Vehicle Id' must not be empty.");
    }

    [Fact]
    public async Task StartRide_WhenNoRiderHeaderIsGiven_ShouldReturnBadRequestWithTheField()
    {
        var vehicleId = ridesApiFactory.FleetHandler.AddVehicle();

        var response = await _httpClient.PostAsJsonAsync("/rides", new { vehicleId }, Cancellation);

        var problem = await ShouldBeProblemAsync(response, HttpStatusCode.BadRequest);
        problem.GetProperty("errors").GetProperty("riderId")[0].GetString().ShouldBe("'Rider Id' must not be empty.");
    }

    [Fact]
    public async Task StartRide_WhenTheRiderHeaderIsNotAGuid_ShouldReturnBadRequestWithTheField()
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "/rides")
        {
            Content = JsonContent.Create(new { vehicleId = ridesApiFactory.FleetHandler.AddVehicle() }),
        };
        request.Headers.Add("X-Rider-Id", "not-a-guid");

        var response = await _httpClient.SendAsync(request, Cancellation);

        var problem = await ShouldBeProblemAsync(response, HttpStatusCode.BadRequest);
        problem.GetProperty("errors").GetProperty("riderId")[0].GetString().ShouldBe("'Rider Id' must not be empty.");
    }

    [Fact]
    public async Task FinishRide_WhenTheRideEndedAndFleetIsDown_ShouldStillReturnConflict()
    {
        var vehicleId = ridesApiFactory.FleetHandler.AddVehicle();
        var started = await (await StartAsync(vehicleId)).Content.ReadFromJsonAsync<JsonElement>(Cancellation);
        var cancel = $"/rides/{started.GetProperty("id").GetGuid()}/cancel";
        (await PatchAsync(cancel)).EnsureSuccessStatusCode();

        // Fleet no longer knows the vehicle, yet the ended ride must answer 409, not 404 or 500.
        ridesApiFactory.FleetHandler.RemoveVehicle(vehicleId);
        var response = await PatchAsync(cancel.Replace("/cancel", "/finish", StringComparison.Ordinal));

        await ShouldBeProblemAsync(response, HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task StartRide_WhenTheRiderHasARideInProgress_ShouldReturnConflict()
    {
        var riderId = Guid.NewGuid();
        (await StartAsync(ridesApiFactory.FleetHandler.AddVehicle(), riderId)).EnsureSuccessStatusCode();

        var response = await StartAsync(ridesApiFactory.FleetHandler.AddVehicle(), riderId);

        await ShouldBeProblemAsync(response, HttpStatusCode.Conflict);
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
        var response = await PatchAsync($"/rides/{Guid.NewGuid()}/{action}");

        await ShouldBeProblemAsync(response, HttpStatusCode.NotFound);
    }

    private async Task<HttpResponseMessage> StartAsync(
        Guid vehicleId,
        Guid? riderId = null)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "/rides")
        {
            Content = JsonContent.Create(new { vehicleId }),
        };
        var riderHeader = (riderId ?? Guid.NewGuid()).ToString();
        request.Headers.Add("X-Rider-Id", riderHeader);

        return await _httpClient.SendAsync(request, Cancellation);
    }

    private Task<HttpResponseMessage> PatchAsync(string route) =>
        _httpClient.PatchAsync(route, content: null, Cancellation);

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
