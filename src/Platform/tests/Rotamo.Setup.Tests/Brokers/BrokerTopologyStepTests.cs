using Microsoft.Extensions.Logging.Abstractions;
using Rotamo.Contracts.Topologies;
using Rotamo.Setup.Brokers;
using Rotamo.Setup.Tests.Fakes;
using Shouldly;

namespace Rotamo.Setup.Tests.Brokers;

public sealed class BrokerTopologyStepTests
{
    [Fact]
    public async Task Does_not_contact_the_broker_when_the_catalog_is_empty()
    {
        var opened = false;
        var step = new BrokerTopologyStep(
            TopologyCatalog.Empty,
            _ =>
            {
                opened = true;
                throw new InvalidOperationException("The broker must not be contacted.");
            },
            NullLogger<BrokerTopologyStep>.Instance);

        await step.RunAsync(TestContext.Current.CancellationToken);

        opened.ShouldBeFalse();
    }

    [Fact]
    public async Task Declares_exchanges_then_queues_then_bindings()
    {
        var admin = new RecordingAdmin();
        var catalog = new TopologyCatalog(
            [new ExchangeDefinition("rotamo.rides")],
            [new QueueDefinition("billing.rides-events")],
            [new BindingDefinition("rotamo.rides", "billing.rides-events", "ride.finished.v1")]);
        var step = new BrokerTopologyStep(
            catalog,
            _ => Task.FromResult(new BrokerSession(admin, new NoopDisposable())),
            NullLogger<BrokerTopologyStep>.Instance);

        await step.RunAsync(TestContext.Current.CancellationToken);

        admin.Calls.ShouldBe(
        [
            "exchange rotamo.rides",
            "queue billing.rides-events",
            "bind rotamo.rides billing.rides-events ride.finished.v1",
        ]);
    }
}
