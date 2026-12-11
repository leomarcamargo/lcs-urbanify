using Microsoft.Extensions.Logging.Abstractions;
using Rotamo.Contracts.Topologies;
using Rotamo.Setup.Brokers;
using Rotamo.Setup.Tests.Fakes;
using Shouldly;

namespace Rotamo.Setup.Tests.Brokers;

public sealed class BrokerTopologyStepTests
{
    [Fact]
    public async Task RunAsync_WhenTheCatalogIsEmpty_ShouldNotContactTheBroker()
    {
        var opened = false;
        var brokerTopologyStep = new BrokerTopologyStep(
            TopologyCatalog.Empty,
            _ =>
            {
                opened = true;
                throw new InvalidOperationException("The broker must not be contacted.");
            },
            NullLogger<BrokerTopologyStep>.Instance);

        await brokerTopologyStep.RunAsync(TestContext.Current.CancellationToken);

        opened.ShouldBeFalse();
    }

    [Fact]
    public async Task RunAsync_ShouldDeclareExchangesThenQueuesThenBindings()
    {
        var recordingAdmin = new RecordingAdmin();
        var topologyCatalog = new TopologyCatalog(
            [new ExchangeDefinition("rotamo.rides")],
            [new QueueDefinition("billing.rides-events")],
            [new BindingDefinition("rotamo.rides", "billing.rides-events", "ride.finished.v1")]);
        var brokerTopologyStep = new BrokerTopologyStep(
            topologyCatalog,
            _ => Task.FromResult(new BrokerSession(recordingAdmin, new NoopDisposable())),
            NullLogger<BrokerTopologyStep>.Instance);

        await brokerTopologyStep.RunAsync(TestContext.Current.CancellationToken);

        recordingAdmin.Calls.ShouldBe(
        [
            "exchange rotamo.rides",
            "queue billing.rides-events",
            "bind rotamo.rides billing.rides-events ride.finished.v1",
        ]);
    }
}
