using RabbitMQ.Client;

namespace Rotamo.Setup.Brokers;

/// <summary>Releases a RabbitMQ channel and then its connection.</summary>
internal sealed class RabbitMqConnectionHandle(
    IChannel channel,
    IConnection connection) : IAsyncDisposable
{
    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        await channel.DisposeAsync().ConfigureAwait(false);
        await connection.DisposeAsync().ConfigureAwait(false);
    }
}
