namespace Rotamo.Rides.Domain.Exceptions;

/// <summary>A business rule refused the operation.</summary>
/// <param name="message">Why it was refused. It is returned to the caller.</param>
public sealed class BusinessException(string message) : Exception(message);
