using Rotamo.Domain.Core.Abstractions;

namespace Rotamo.Domain.Core.Entities;

/// <summary>The base of an entity that records when it was created and last changed.</summary>
public abstract class AuditableEntity : IAuditable
{
    /// <inheritdoc />
    public DateTimeOffset CreatedAt { get; private set; }

    /// <inheritdoc />
    public DateTimeOffset? UpdatedAt { get; private set; }
}
