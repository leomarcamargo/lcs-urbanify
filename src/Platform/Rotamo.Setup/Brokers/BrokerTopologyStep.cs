using Microsoft.Extensions.Logging;
using Rotamo.Contracts.Topologies;
using Rotamo.Setup.Abstractions;

namespace Rotamo.Setup.Brokers;

/// <summary>Declares the exchanges, queues and bindings of the <see cref="TopologyCatalog"/> before any service starts.</summary>
/// <param name="catalog">The topology to declare.</param>
/// <param name="adminFactory">Opens the broker connection and gives access to the broker operations.</param>
/// <param name="logger">The logger.</param>
internal sealed partial class BrokerTopologyStep(
    TopologyCatalog catalog,
    Func<CancellationToken, Task<BrokerSession>> adminFactory,
    ILogger<BrokerTopologyStep> logger) : ISetupStep
{
    /// <inheritdoc />
    public string Name => "RabbitMQ topology";

    /// <inheritdoc />
    public async Task RunAsync(CancellationToken cancellationToken)
    {
        // An empty catalog declares nothing, so the broker is not even contacted.
        if (catalog.Exchanges.Count == 0 && catalog.Queues.Count == 0 && catalog.Bindings.Count == 0)
        {
            LogEmpty(logger);
            return;
        }

        await using var session = await adminFactory(cancellationToken).ConfigureAwait(false);
        var admin = session.Admin;

        foreach (var exchange in catalog.Exchanges)
        {
            await admin.DeclareExchangeAsync(exchange.Name, cancellationToken).ConfigureAwait(false);
        }

        foreach (var queue in catalog.Queues)
        {
            await admin.DeclareQueueAsync(queue.Name, cancellationToken).ConfigureAwait(false);
        }

        foreach (var binding in catalog.Bindings)
        {
            await admin.BindAsync(binding.Exchange, binding.Queue, binding.RoutingKey, cancellationToken)
                .ConfigureAwait(false);
        }

        LogDeclared(logger, catalog.Exchanges.Count, catalog.Queues.Count, catalog.Bindings.Count);
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "The topology catalog is empty: nothing to declare.")]
    private static partial void LogEmpty(ILogger logger);

    [LoggerMessage(Level = LogLevel.Information, Message = "Declared {Exchanges} exchanges, {Queues} queues and {Bindings} bindings.")]
    private static partial void LogDeclared(
        ILogger logger,
        int exchanges,
        int queues,
        int bindings);
}
