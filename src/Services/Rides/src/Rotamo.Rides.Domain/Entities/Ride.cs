using Rotamo.Infrastructure.Persistence.Abstractions;
using Rotamo.Rides.Domain.Enums;

namespace Rotamo.Rides.Domain.Entities;

/// <summary>The use of a vehicle from start to end.</summary>
public sealed class Ride : IAuditable
{
    /// <summary>The identifier.</summary>
    public Guid Id { get; set; }

    /// <summary>The vehicle used.</summary>
    public Guid VehicleId { get; set; }

    /// <summary>When the ride started.</summary>
    public DateTimeOffset StartedAt { get; set; }

    /// <summary>When the ride was finished or cancelled.</summary>
    public DateTimeOffset? FinishedAt { get; set; }

    /// <summary>The current status.</summary>
    public RideStatus Status { get; set; }

    /// <inheritdoc />
    public DateTimeOffset CreatedAt { get; private set; }

    /// <inheritdoc />
    public DateTimeOffset? UpdatedAt { get; private set; }
}
