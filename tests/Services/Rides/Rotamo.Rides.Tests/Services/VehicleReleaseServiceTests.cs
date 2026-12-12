using Microsoft.Extensions.Logging.Abstractions;
using Rotamo.Rides.Application.Services;
using Rotamo.Rides.Tests.Fakes;
using Shouldly;

namespace Rotamo.Rides.Tests.Services;

public sealed class VehicleReleaseServiceTests
{
    private readonly FakeFleetClient _fakeFleetClient = new();
    private readonly VehicleReleaseService _vehicleReleaseService;
    private readonly Guid _vehicleId = Guid.CreateVersion7();
    private readonly Guid _rideId = Guid.CreateVersion7();

    public VehicleReleaseServiceTests() =>
        _vehicleReleaseService = new VehicleReleaseService(
            _fakeFleetClient,
            NullLogger<VehicleReleaseService>.Instance);

    [Fact]
    public async Task TryReleaseAsync_ShouldReleaseTheVehicleOfTheRide()
    {
        var released = await _vehicleReleaseService.TryReleaseAsync(_vehicleId, _rideId);

        released.ShouldBeTrue();
        _fakeFleetClient.Releases.ShouldBe([(_vehicleId, _rideId)]);
    }

    [Fact]
    public async Task TryReleaseAsync_WhenFleetFails_ShouldReturnFalseWithoutThrowing()
    {
        _fakeFleetClient.ThrowOnRelease = true;

        var released = await _vehicleReleaseService.TryReleaseAsync(_vehicleId, _rideId);

        released.ShouldBeFalse();
    }

    [Fact]
    public async Task TryReleaseAsync_ShouldUseItsOwnTimeoutInsteadOfTheRequestToken()
    {
        await _vehicleReleaseService.TryReleaseAsync(_vehicleId, _rideId);

        // The release compensates for a request that may be cancelled, so its token is not the request's.
        _fakeFleetClient.LastReleaseToken.CanBeCanceled.ShouldBeTrue();
        _fakeFleetClient.LastReleaseToken.ShouldNotBe(TestContext.Current.CancellationToken);
    }
}
