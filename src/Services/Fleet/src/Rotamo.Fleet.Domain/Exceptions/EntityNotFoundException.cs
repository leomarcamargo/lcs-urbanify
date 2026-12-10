namespace Rotamo.Fleet.Domain.Exceptions;

/// <summary>The requested entity does not exist.</summary>
/// <param name="entity">The entity name.</param>
/// <param name="id">The identifier that was not found.</param>
public sealed class EntityNotFoundException(
    string entity,
    Guid id)
    : Exception($"{entity} with id '{id}' was not found");
