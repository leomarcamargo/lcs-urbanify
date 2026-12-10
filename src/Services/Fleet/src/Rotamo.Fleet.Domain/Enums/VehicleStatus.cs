namespace Rotamo.Fleet.Domain.Enums;

/// <summary>Whether a vehicle can be used.</summary>
public enum VehicleStatus
{
    /// <summary>Free to start a ride.</summary>
    Available,

    /// <summary>Being used in a ride.</summary>
    InRide,

    /// <summary>Not offered to riders.</summary>
    OutOfService,
}
