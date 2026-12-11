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
        var lifetime = new FakeLifetime();
        var runner = new SetupRunner([new FakeStep("a", calls), new FakeStep("b", calls)], lifetime, NullLogger<SetupRunner>.Instance);

        await runner.StartAsync(TestContext.Current.CancellationToken);
        await runner.ExecuteTask!;

        calls.ShouldBe(["a", "b"]);
        lifetime.Stopped.ShouldBeTrue();
    }

    [Fact]
    public async Task ExecuteAsync_WhenAStepThrows_ShouldStopWithAFailureExitCode()
    {
        var previous = Environment.ExitCode;
        try
        {
            var calls = new List<string>();
            var lifetime = new FakeLifetime();
            var runner = new SetupRunner(
                [new FakeStep("a", calls, fail: true), new FakeStep("b", calls)],
                lifetime,
                NullLogger<SetupRunner>.Instance);

            await runner.StartAsync(TestContext.Current.CancellationToken);
            await runner.ExecuteTask!;

            Environment.ExitCode.ShouldBe(1);
            calls.ShouldBe(["a"]);
            lifetime.Stopped.ShouldBeTrue();
        }
        finally
        {
            Environment.ExitCode = previous;
        }
    }
}
