namespace Rotamo.Rides.Domain.Enums;

/// <summary>The stage of a ride.</summary>
public enum RideStatus
{
    /// <summary>In progress.</summary>
    Started,

    /// <summary>Ended by the rider.</summary>
    Finished,

    /// <summary>Cancelled before the end.</summary>
    Cancelled,
}
