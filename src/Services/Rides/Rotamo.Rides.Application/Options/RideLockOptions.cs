using System.ComponentModel.DataAnnotations;

namespace Rotamo.Rides.Application.Options;

/// <summary>How the distributed locks that serialize ride starts are acquired.</summary>
public sealed class RideLockOptions
{
    /// <summary>The configuration section.</summary>
    public const string SectionName = "RideLocks";

    /// <summary>How long a start waits for each lock before it is refused as a conflict.</summary>
    [Range(typeof(TimeSpan), "00:00:00", "00:00:30", ParseLimitsInInvariantCulture = true)]
    public TimeSpan AcquireTimeout { get; set; } = TimeSpan.FromMilliseconds(500);
}
