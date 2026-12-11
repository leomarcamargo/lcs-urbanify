namespace Rotamo.Rides.Application.Enums;

/// <summary>The vehicle status as the Fleet service reports it.</summary>
public enum FleetVehicleStatus
{
    /// <summary>Free to start a ride.</summary>
    Available,

    /// <summary>Held for a ride that has not started yet.</summary>
    Reserved,

    /// <summary>Being used in a ride.</summary>
    InRide,

    /// <summary>Taken out for maintenance.</summary>
    Maintenance,

    /// <summary>Not offered to riders.</summary>
    Unavailable,
}
