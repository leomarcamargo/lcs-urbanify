using Rotamo.Fleet.Domain.Enums;
using Rotamo.Infrastructure.Persistence.Abstractions;

namespace Rotamo.Fleet.Domain.Entities;

/// <summary>A vehicle of the fleet.</summary>
public sealed class Vehicle : IAuditable
{
    /// <summary>The identifier.</summary>
    public Guid Id { get; set; }

    /// <summary>The license plate, unique in the fleet.</summary>
    public required string Plate { get; set; }

    /// <summary>The current status.</summary>
    public VehicleStatus Status { get; set; }

    /// <inheritdoc />
    public DateTimeOffset CreatedAt { get; private set; }

    /// <inheritdoc />
    public DateTimeOffset? UpdatedAt { get; private set; }
}
