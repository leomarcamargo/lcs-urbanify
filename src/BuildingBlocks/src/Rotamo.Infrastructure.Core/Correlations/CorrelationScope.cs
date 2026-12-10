namespace Rotamo.Infrastructure.Core.Correlations;

/// <summary>Restores the previous correlation id when the scope ends.</summary>
internal sealed class CorrelationScope(
    AsyncLocal<string?> current,
    string? previous) : IDisposable
{
    /// <inheritdoc />
    public void Dispose() => current.Value = previous;
}
