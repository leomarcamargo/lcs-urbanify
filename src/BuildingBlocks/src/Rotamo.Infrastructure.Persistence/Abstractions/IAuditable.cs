using Rotamo.Infrastructure.Persistence.Interceptors;

namespace Rotamo.Infrastructure.Persistence.Abstractions;

/// <summary>
/// An entity that records when it was created and last changed. The values are written by
/// <see cref="AuditSaveChangesInterceptor"/>, so the setters can stay private.
/// </summary>
public interface IAuditable
{
    /// <summary>Gets when the entity was first saved.</summary>
    DateTimeOffset CreatedAt { get; }

    /// <summary>Gets when the entity was last changed, or <see langword="null"/> if it never was.</summary>
    DateTimeOffset? UpdatedAt { get; }
}
