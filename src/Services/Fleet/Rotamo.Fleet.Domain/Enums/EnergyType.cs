namespace Rotamo.Fleet.Domain.Enums;

/// <summary>What moves a vehicle.</summary>
public enum EnergyType
{
    // The values start at 1, so a request that leaves the energy type out is invalid instead of taking the first one.

    /// <summary>A battery.</summary>
    Electric = 1,

    /// <summary>A combustion engine.</summary>
    Combustion = 2,
}
