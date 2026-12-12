using System.Net;
using Rotamo.Rides.IntegrationTests.Fixtures;
using Shouldly;

namespace Rotamo.Rides.IntegrationTests.Endpoints;

/// <summary>Proves that the database alone keeps the single active ride rule when Redis goes down.</summary>
public sealed class RideConcurrencyWithoutRedisTests(RidesApiFactory ridesApiFactory) : IClassFixture<RidesApiFactory>
{
    private const int ParallelStarts = 50;

    private readonly HttpClient _httpClient = ridesApiFactory.CreateClient();

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    [Fact]
    public async Task StartRide_WhenRedisStopsInTheMiddleOfTheTest_ShouldKeepOneActiveRidePerVehicleAndRider()
    {
        // With Redis up, one ride starts normally and holds its vehicle and its rider.
        var heldVehicleId = ridesApiFactory.FleetHandler.AddVehicle();
        var heldRiderId = Guid.NewGuid();
        var before = await RideLoad.StartAllAsync(_httpClient, [(heldVehicleId, heldRiderId)], Cancellation);
        before.ShouldBe([HttpStatusCode.Created]);

        await ridesApiFactory.StopRedisAsync();

        // Same vehicle: no lock is left to serialize, and the answer is still one ride and 409 for the rest.
        var vehicleId = ridesApiFactory.FleetHandler.AddVehicle();
        var sameVehicle = Enumerable.Range(0, ParallelStarts).Select(_ => (vehicleId, Guid.NewGuid())).ToArray();
        var vehicleCodes = await RideLoad.StartAllAsync(_httpClient, sameVehicle, Cancellation);

        vehicleCodes.Count(code => code == HttpStatusCode.Created).ShouldBe(1, string.Join(',', vehicleCodes.Distinct()));
        vehicleCodes.Count(code => code == HttpStatusCode.Conflict).ShouldBe(ParallelStarts - 1);
        (await RideLoad.CountActiveAsync(ridesApiFactory, vehicleId, null, Cancellation)).ShouldBe(1);

        // Same rider: the unique index refuses the losers and their vehicles are given back.
        var riderId = Guid.NewGuid();
        var vehicleIds = Enumerable.Range(0, ParallelStarts).Select(_ => ridesApiFactory.FleetHandler.AddVehicle()).ToArray();
        var sameRider = vehicleIds.Select(id => (id, riderId)).ToArray();
        var riderCodes = await RideLoad.StartAllAsync(_httpClient, sameRider, Cancellation);

        riderCodes.Count(code => code == HttpStatusCode.Created).ShouldBe(1, string.Join(',', riderCodes.Distinct()));
        riderCodes.Count(code => code == HttpStatusCode.Conflict).ShouldBe(ParallelStarts - 1);
        (await RideLoad.CountActiveAsync(ridesApiFactory, null, riderId, Cancellation)).ShouldBe(1);
        vehicleIds.Count(id => ridesApiFactory.FleetHandler.StatusOf(id) != "Available").ShouldBe(1);

        // The ride that started before the outage still blocks its vehicle and its rider.
        var again = await RideLoad.StartAllAsync(
            _httpClient,
            [(heldVehicleId, Guid.NewGuid()), (ridesApiFactory.FleetHandler.AddVehicle(), heldRiderId)],
            Cancellation);
        again.ShouldAllBe(code => code == HttpStatusCode.Conflict);
        (await RideLoad.CountActiveAsync(ridesApiFactory, heldVehicleId, null, Cancellation)).ShouldBe(1);
        (await RideLoad.CountActiveAsync(ridesApiFactory, null, heldRiderId, Cancellation)).ShouldBe(1);
    }
}
