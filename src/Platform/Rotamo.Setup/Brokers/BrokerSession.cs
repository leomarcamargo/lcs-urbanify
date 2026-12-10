using Rotamo.Setup.Abstractions;

namespace Rotamo.Setup.Brokers;

/// <summary>A broker connection that is closed when the session is disposed.</summary>
/// <param name="Admin">The broker operations.</param>
/// <param name="Connection">The resource released on dispose.</param>
internal sealed record BrokerSession(
    IBrokerAdmin Admin,
    IAsyncDisposable Connection) : IAsyncDisposable
{
    /// <inheritdoc />
    public ValueTask DisposeAsync() => Connection.DisposeAsync();
}
