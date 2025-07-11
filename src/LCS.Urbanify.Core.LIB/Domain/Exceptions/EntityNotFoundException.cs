namespace LCS.Urbanify.Core.LIB.Domain.Exceptions;

public class EntityNotFoundException(string entity, Guid id)
    : Exception($"{entity} with id '{id}' was not found");