namespace Rotamo.Domain.Core.Abstractions;

/// <summary>
/// An entity that records when it was created and last changed. The persistence layer writes the values, so the setters
/// can stay private.
/// </summary>
public interface IAuditable
{
    /// <summary>Gets when the entity was first saved.</summary>
    DateTimeOffset CreatedAt { get; }

    /// <summary>Gets when the entity was last changed, or <see langword="null"/> if it never was.</summary>
    DateTimeOffset? UpdatedAt { get; }
}
