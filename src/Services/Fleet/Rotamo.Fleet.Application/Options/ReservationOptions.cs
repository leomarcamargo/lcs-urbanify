using System.ComponentModel.DataAnnotations;

namespace Rotamo.Fleet.Application.Options;

/// <summary>How long reservations last and how often the expired ones are released.</summary>
public sealed class ReservationOptions
{
    /// <summary>The configuration section.</summary>
    public const string SectionName = "Reservations";

    /// <summary>How long a ride has to confirm its reservation.</summary>
    [Range(typeof(TimeSpan), "00:00:01", "1.00:00:00", ParseLimitsInInvariantCulture = true)]
    public TimeSpan Duration { get; set; } = TimeSpan.FromMinutes(5);

    /// <summary>How often the expired reservations are released.</summary>
    [Range(typeof(TimeSpan), "00:00:01", "1.00:00:00", ParseLimitsInInvariantCulture = true)]
    public TimeSpan SweepInterval { get; set; } = TimeSpan.FromSeconds(30);
}
