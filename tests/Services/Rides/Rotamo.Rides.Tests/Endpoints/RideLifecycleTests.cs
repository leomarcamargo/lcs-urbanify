using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Rotamo.Rides.Domain.Entities;
using Rotamo.Rides.Infrastructure.Data.Contexts;
using Rotamo.Rides.Tests.Fixtures;
using Shouldly;

namespace Rotamo.Rides.Tests.Endpoints;

public sealed class RideLifecycleTests(RidesApiFactory ridesApiFactory) : IClassFixture<RidesApiFactory>
{
    private readonly HttpClient _httpClient = ridesApiFactory.CreateClient();

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    [Fact]
    public async Task StartRide_WhenTheVehicleIsAvailable_ShouldReserveAndConfirmTheVehicle()
    {
        var vehicleId = ridesApiFactory.FleetHandler.AddVehicle();

        (await StartAsync(vehicleId, Guid.NewGuid())).StatusCode.ShouldBe(HttpStatusCode.Created);

        ridesApiFactory.FleetHandler.StatusOf(vehicleId).ShouldBe("InRide");
    }

    [Fact]
    public async Task StartRide_WhenStoringTheRideFails_ShouldReleaseTheReservation()
    {
        var vehicleId = ridesApiFactory.FleetHandler.AddVehicle();
        var releasesBefore = ridesApiFactory.FleetHandler.Releases.Count;

        // Another start slips in after the checks and before the write, so the unique index refuses this ride.
        ridesApiFactory.FleetHandler.OnReservation = _ => StoreActiveRideOf(vehicleId);
        HttpResponseMessage response;
        try
        {
            response = await StartAsync(vehicleId, Guid.NewGuid());
        }
        finally
        {
            ridesApiFactory.FleetHandler.OnReservation = null;
        }

        response.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        var release = ridesApiFactory.FleetHandler.Releases.Skip(releasesBefore).ShouldHaveSingleItem();
        release.VehicleId.ShouldBe(vehicleId);
        ridesApiFactory.FleetHandler.StatusOf(vehicleId).ShouldBe("Available");
    }

    [Fact]
    public async Task StartRide_WhenTheVehicleIsAlreadyHeldInFleet_ShouldReturnConflictAndCreateNoRide()
    {
        // Fleet sees the vehicle as available in the status call, then refuses the reservation.
        var vehicleId = ridesApiFactory.FleetHandler.AddVehicle();
        ridesApiFactory.FleetHandler.OnReservation = _ => ridesApiFactory.FleetHandler.Hold(vehicleId, Guid.NewGuid());
        try
        {
            var response = await StartAsync(vehicleId, Guid.NewGuid());

            response.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        }
        finally
        {
            ridesApiFactory.FleetHandler.OnReservation = null;
        }

        var ofVehicle = await _httpClient.GetFromJsonAsync<JsonElement>($"/api/v1/rides/vehicle/{vehicleId}", Cancellation);
        ofVehicle.GetArrayLength().ShouldBe(0);
    }

    [Fact]
    public async Task FinishRide_WhenTheRideIsInProgress_ShouldReleaseTheVehicleInFleet()
    {
        var vehicleId = ridesApiFactory.FleetHandler.AddVehicle();
        var rideId = await StartAndReadIdAsync(vehicleId);

        (await PatchAsync($"/api/v1/rides/{rideId}/finish")).StatusCode.ShouldBe(HttpStatusCode.OK);

        ridesApiFactory.FleetHandler.Releases.ShouldContain((vehicleId, rideId));
        ridesApiFactory.FleetHandler.StatusOf(vehicleId).ShouldBe("Available");
    }

    [Fact]
    public async Task CancelRide_WhenTheRideIsInProgress_ShouldReleaseTheVehicleInFleet()
    {
        var vehicleId = ridesApiFactory.FleetHandler.AddVehicle();
        var rideId = await StartAndReadIdAsync(vehicleId);

        (await PatchAsync($"/api/v1/rides/{rideId}/cancel")).StatusCode.ShouldBe(HttpStatusCode.OK);

        ridesApiFactory.FleetHandler.Releases.ShouldContain((vehicleId, rideId));
        ridesApiFactory.FleetHandler.StatusOf(vehicleId).ShouldBe("Available");
    }

    [Fact]
    public async Task FinishRide_WhenTheReleaseFails_ShouldStillFinishTheRide()
    {
        var vehicleId = ridesApiFactory.FleetHandler.AddVehicle();
        var rideId = await StartAndReadIdAsync(vehicleId);

        ridesApiFactory.FleetHandler.FailReleases = true;
        HttpResponseMessage response;
        try
        {
            response = await PatchAsync($"/api/v1/rides/{rideId}/finish");
        }
        finally
        {
            ridesApiFactory.FleetHandler.FailReleases = false;
        }

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var read = await _httpClient.GetFromJsonAsync<JsonElement>($"/api/v1/rides/{rideId}", Cancellation);
        read.GetProperty("status").GetString().ShouldBe("Finished");
    }

    [Fact]
    public async Task GetMyRides_WhenFilteredAndPaged_ShouldReturnOnlyTheRidesOfTheRider()
    {
        var riderId = Guid.NewGuid();
        var finishedId = await StartAndReadIdAsync(ridesApiFactory.FleetHandler.AddVehicle(), riderId);
        (await PatchAsync($"/api/v1/rides/{finishedId}/finish")).EnsureSuccessStatusCode();
        var activeId = await StartAndReadIdAsync(ridesApiFactory.FleetHandler.AddVehicle(), riderId);
        await StartAndReadIdAsync(ridesApiFactory.FleetHandler.AddVehicle());

        var all = await GetMineAsync(riderId, "?pageSize=1&page=1");
        var finished = await GetMineAsync(riderId, "?status=Finished");

        all.GetProperty("totalCount").GetInt32().ShouldBe(2);
        all.GetProperty("items").EnumerateArray().Select(ride => ride.GetProperty("id").GetGuid()).ShouldBe([activeId]);
        finished.GetProperty("items").EnumerateArray().Select(ride => ride.GetProperty("id").GetGuid()).ShouldBe([finishedId]);
    }

    [Fact]
    public async Task GetMyRides_WhenNoRiderHeaderIsGiven_ShouldReturnBadRequest()
    {
        var response = await _httpClient.GetAsync("/api/v1/rides", Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Theory]
    [InlineData("?page=0")]
    [InlineData("?pageSize=101")]
    [InlineData("?status=Unknown")]
    public async Task GetMyRides_WhenTheQueryIsInvalid_ShouldReturnBadRequest(string query)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, $"/api/v1/rides{query}");
        request.Headers.Add("X-Rider-Id", Guid.NewGuid().ToString());

        var response = await _httpClient.SendAsync(request, Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    // Stores a ride that is already active for the vehicle, as a concurrent start that won the race would.
    private void StoreActiveRideOf(Guid vehicleId)
    {
        using var scope = ridesApiFactory.Services.CreateScope();
        var ridesDbContext = scope.ServiceProvider.GetRequiredService<RidesDbContext>();
        var ride = Ride.Request(vehicleId, Guid.NewGuid());
        ride.Start(TimeProvider.System);
        ridesDbContext.Rides.Add(ride);
        ridesDbContext.SaveChanges();
    }

    private async Task<Guid> StartAndReadIdAsync(
        Guid vehicleId,
        Guid? riderId = null)
    {
        var response = await StartAsync(vehicleId, riderId ?? Guid.NewGuid());
        response.EnsureSuccessStatusCode();
        var created = await response.Content.ReadFromJsonAsync<JsonElement>(Cancellation);
        return created.GetProperty("id").GetGuid();
    }

    private async Task<HttpResponseMessage> StartAsync(
        Guid vehicleId,
        Guid riderId)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/rides")
        {
            Content = JsonContent.Create(new { vehicleId }),
        };
        request.Headers.Add("X-Rider-Id", riderId.ToString());

        return await _httpClient.SendAsync(request, Cancellation);
    }

    private async Task<JsonElement> GetMineAsync(
        Guid riderId,
        string query)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, $"/api/v1/rides{query}");
        request.Headers.Add("X-Rider-Id", riderId.ToString());
        var response = await _httpClient.SendAsync(request, Cancellation);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<JsonElement>(Cancellation);
    }

    private Task<HttpResponseMessage> PatchAsync(string route) =>
        _httpClient.PatchAsync(route, content: null, Cancellation);
}
