using Rotamo.Infrastructure.Core.Abstractions;

namespace Rotamo.Infrastructure.Core.Correlations;

/// <summary>An <see cref="ICorrelationContext"/> that flows with the asynchronous call chain.</summary>
public sealed class CorrelationContext : ICorrelationContext
{
    private static readonly AsyncLocal<string?> _current = new();

    /// <inheritdoc />
    public string CorrelationId => _current.Value ??= Guid.CreateVersion7().ToString("N");

    /// <inheritdoc />
    public IDisposable BeginScope(string correlationId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(correlationId);

        var previous = _current.Value;
        _current.Value = correlationId;
        return new CorrelationScope(_current, previous);
    }
}
