namespace Rotamo.Fleet.Domain.Enums;

/// <summary>The state of a reservation.</summary>
public enum ReservationStatus
{
    /// <summary>Holds the vehicle until the ride is confirmed or the reservation expires.</summary>
    Active = 1,

    /// <summary>The ride started and holds the vehicle until it is released.</summary>
    Confirmed = 2,

    /// <summary>Given up by the ride.</summary>
    Released = 3,

    /// <summary>Not confirmed in time.</summary>
    Expired = 4,
}
