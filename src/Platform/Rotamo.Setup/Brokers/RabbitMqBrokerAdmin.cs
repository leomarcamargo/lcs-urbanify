using RabbitMQ.Client;
using Rotamo.Setup.Abstractions;

namespace Rotamo.Setup.Brokers;

/// <summary>Declares the topology over one RabbitMQ channel.</summary>
internal sealed class RabbitMqBrokerAdmin(IChannel channel) : IBrokerAdmin
{
    /// <inheritdoc />
    public Task DeclareExchangeAsync(
        string name,
        CancellationToken cancellationToken) =>
        channel.ExchangeDeclareAsync(name, ExchangeType.Topic, durable: true, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public Task DeclareQueueAsync(
        string name,
        CancellationToken cancellationToken) =>
        channel.QueueDeclareAsync(
            name,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: new Dictionary<string, object?> { ["x-queue-type"] = "quorum" },
            cancellationToken: cancellationToken);

    /// <inheritdoc />
    public Task BindAsync(
        string exchange,
        string queue,
        string routingKey,
        CancellationToken cancellationToken) =>
        channel.QueueBindAsync(queue, exchange, routingKey, cancellationToken: cancellationToken);
}
