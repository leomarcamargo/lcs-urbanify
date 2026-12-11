using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using Rotamo.Setup.Runners;
using Rotamo.Setup.Tests.Fakes;
using Shouldly;

namespace Rotamo.Setup.Tests.Runners;

public sealed class SetupRunnerTests
{
    [Fact]
    public async Task ExecuteAsync_ShouldRunTheStepsInOrderAndStopTheHost()
    {
        var calls = new List<string>();
        var fakeLifetime = new FakeLifetime();
        var setupRunner = new SetupRunner([new FakeStep("a", calls), new FakeStep("b", calls)], fakeLifetime, NullLogger<SetupRunner>.Instance);

        await setupRunner.StartAsync(TestContext.Current.CancellationToken);
        await setupRunner.ExecuteTask!;

        calls.ShouldBe(["a", "b"]);
        fakeLifetime.Stopped.ShouldBeTrue();
    }

    [Fact]
    public async Task ExecuteAsync_WhenAStepThrows_ShouldStopWithAFailureExitCode()
    {
        var previous = Environment.ExitCode;
        try
        {
            var calls = new List<string>();
            var fakeLifetime = new FakeLifetime();
            var setupRunner = new SetupRunner(
                [new FakeStep("a", calls, fail: true), new FakeStep("b", calls)],
                fakeLifetime,
                NullLogger<SetupRunner>.Instance);

            await setupRunner.StartAsync(TestContext.Current.CancellationToken);
            await setupRunner.ExecuteTask!;

            Environment.ExitCode.ShouldBe(1);
            calls.ShouldBe(["a"]);
            fakeLifetime.Stopped.ShouldBeTrue();
        }
        finally
        {
            Environment.ExitCode = previous;
        }
    }
}
