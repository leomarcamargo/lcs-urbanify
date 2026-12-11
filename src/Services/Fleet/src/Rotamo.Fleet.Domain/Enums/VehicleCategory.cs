namespace Rotamo.Fleet.Domain.Enums;

/// <summary>The class of a vehicle.</summary>
public enum VehicleCategory
{
    // The values start at 1, so a request that leaves the category out is invalid instead of taking the first one.

    /// <summary>The basic class.</summary>
    Economy = 1,

    /// <summary>The intermediate class.</summary>
    Comfort = 2,

    /// <summary>The top class.</summary>
    Premium = 3,
}
