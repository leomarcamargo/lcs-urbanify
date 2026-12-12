using Microsoft.Extensions.Logging.Abstractions;
using Rotamo.Rides.Application.Services;
using Rotamo.Rides.TestSupport.Fakes;
using Rotamo.Rides.UnitTests.Fakes;
using Shouldly;

namespace Rotamo.Rides.UnitTests.Services;

public sealed class LockReleaseServiceTests
{
    private readonly List<string> _events = [];
    private readonly LockReleaseService _lockReleaseService = new(NullLogger<LockReleaseService>.Instance);

    [Fact]
    public async Task TryReleaseAsync_ShouldReleaseTheLock()
    {
        var fakeLockHandle = new FakeLockHandle("vehicle", _events);

        await _lockReleaseService.TryReleaseAsync(fakeLockHandle);

        _events.ShouldBe(["release vehicle"]);
    }

    [Fact]
    public async Task TryReleaseAsync_WhenTheReleaseFails_ShouldNotThrow()
    {
        var fakeLockHandle = new FakeLockHandle("vehicle", _events) { ThrowOnRelease = true };

        await Should.NotThrowAsync(async () => await _lockReleaseService.TryReleaseAsync(fakeLockHandle));

        _events.ShouldBe(["release vehicle"]);
    }
}
