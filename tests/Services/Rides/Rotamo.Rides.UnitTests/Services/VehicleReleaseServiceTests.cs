using Microsoft.Extensions.Logging.Abstractions;
using Rotamo.Rides.Application.Services;
using Rotamo.Rides.UnitTests.Fakes;
using Shouldly;

namespace Rotamo.Rides.UnitTests.Services;

public sealed class VehicleReleaseServiceTests
{
    private readonly FakeFleetClient _fakeFleetClient = new();
    private readonly VehicleReleaseService _vehicleReleaseService;
    private readonly Guid _vehicleId = Guid.CreateVersion7();
    private readonly Guid _rideId = Guid.CreateVersion7();

    public VehicleReleaseServiceTests() =>
        _vehicleReleaseService = new VehicleReleaseService(
            _fakeFleetClient,
            TimeProvider.System,
            NullLogger<VehicleReleaseService>.Instance);

    [Fact]
    public async Task TryReleaseAsync_ShouldReleaseTheVehicleOfTheRideOnce()
    {
        await _vehicleReleaseService.TryReleaseAsync(_vehicleId, _rideId);

        _fakeFleetClient.Releases.ShouldBe([(_vehicleId, _rideId)]);
    }

    [Fact]
    public async Task TryReleaseAsync_WhenFleetFailsBriefly_ShouldRepeatUntilItSucceeds()
    {
        _fakeFleetClient.FailedReleases = 2;

        await _vehicleReleaseService.TryReleaseAsync(_vehicleId, _rideId);

        _fakeFleetClient.Releases.Count.ShouldBe(3);
    }

    [Fact]
    public async Task TryReleaseAsync_WhenFleetKeepsFailing_ShouldGiveUpAfterThreeAttemptsWithoutThrowing()
    {
        _fakeFleetClient.ThrowOnRelease = true;

        await Should.NotThrowAsync(() => _vehicleReleaseService.TryReleaseAsync(_vehicleId, _rideId));

        _fakeFleetClient.Releases.Count.ShouldBe(3);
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
