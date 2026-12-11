namespace Rotamo.Infrastructure.Core.Correlations;

/// <summary>
/// Holds the correlation identifier of the operation being processed, so logs, outgoing calls and messages can carry it.
/// </summary>
public interface ICorrelationContext
{
    /// <summary>Gets the current correlation identifier. A new one is created when no scope is active.</summary>
    string CorrelationId { get; }

    /// <summary>Makes <paramref name="correlationId"/> the current identifier until the returned scope is disposed.</summary>
    /// <param name="correlationId">The identifier received from the caller, for example from a header or message.</param>
    /// <returns>A scope that restores the previous identifier when disposed.</returns>
    IDisposable BeginScope(string correlationId);
}
