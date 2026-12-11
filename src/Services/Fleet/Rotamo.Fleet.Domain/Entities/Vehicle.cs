using Rotamo.Domain.Core.Abstractions;
using Rotamo.Domain.Core.Exceptions;
using Rotamo.Fleet.Domain.Enums;

namespace Rotamo.Fleet.Domain.Entities;

/// <summary>A vehicle of the fleet.</summary>
public sealed class Vehicle : IAuditable
{
    // Used by Entity Framework.
    private Vehicle()
    {
    }

    /// <summary>The identifier.</summary>
    public Guid Id { get; private set; }

    /// <summary>The license plate, unique in the fleet.</summary>
    public string Plate { get; private set; } = string.Empty;

    /// <summary>The model.</summary>
    public string Model { get; private set; } = string.Empty;

    /// <summary>The class of the vehicle.</summary>
    public VehicleCategory Category { get; private set; }

    /// <summary>What moves the vehicle.</summary>
    public EnergyType EnergyType { get; private set; }

    /// <summary>The current state.</summary>
    public VehicleStatus Status { get; private set; }

    /// <summary>The ride that holds the vehicle, while it is reserved or in a ride.</summary>
    public Guid? RideId { get; private set; }

    /// <summary>When the reservation expires, while the vehicle is reserved.</summary>
    public DateTimeOffset? ReservedUntil { get; private set; }

    /// <inheritdoc />
    public DateTimeOffset CreatedAt { get; private set; }

    /// <inheritdoc />
    public DateTimeOffset? UpdatedAt { get; private set; }

    /// <summary>Creates an available vehicle.</summary>
    /// <param name="plate">The license plate.</param>
    /// <param name="model">The model.</param>
    /// <param name="category">The class of the vehicle.</param>
    /// <param name="energyType">What moves the vehicle.</param>
    /// <returns>The new vehicle.</returns>
    public static Vehicle Create(
        string plate,
        string model,
        VehicleCategory category,
        EnergyType energyType)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(plate);
        ArgumentException.ThrowIfNullOrWhiteSpace(model);

        if (!Enum.IsDefined(category))
            throw new ArgumentOutOfRangeException(nameof(category), category, "Unknown category.");

        if (!Enum.IsDefined(energyType))
            throw new ArgumentOutOfRangeException(nameof(energyType), energyType, "Unknown energy type.");

        return new Vehicle
        {
            Id = Guid.CreateVersion7(),
            Plate = plate,
            Model = model,
            Category = category,
            EnergyType = energyType,
            Status = VehicleStatus.Available,
        };
    }

    /// <summary>Holds an available vehicle for a ride.</summary>
    /// <param name="rideId">The ride that gets the vehicle.</param>
    /// <param name="until">When the reservation expires.</param>
    /// <param name="timeProvider">The clock.</param>
    /// <exception cref="BusinessException">The vehicle is not available.</exception>
    public void Reserve(
        Guid rideId,
        DateTimeOffset until,
        TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(timeProvider);

        if (rideId == Guid.Empty)
            throw new ArgumentException("A reservation needs a ride.", nameof(rideId));

        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(until, timeProvider.GetUtcNow());

        if (Status != VehicleStatus.Available)
            throw Refused("be reserved");

        Status = VehicleStatus.Reserved;
        RideId = rideId;
        ReservedUntil = until;
    }

    /// <summary>Starts the ride of a reserved vehicle.</summary>
    /// <exception cref="BusinessException">The vehicle is not reserved.</exception>
    public void ConfirmRide()
    {
        if (Status != VehicleStatus.Reserved)
            throw Refused("start a ride");

        Status = VehicleStatus.InRide;
        ReservedUntil = null;
    }

    /// <summary>Frees a vehicle that is reserved or in a ride.</summary>
    /// <exception cref="BusinessException">The vehicle is neither reserved nor in a ride.</exception>
    public void Release()
    {
        if (Status is not (VehicleStatus.Reserved or VehicleStatus.InRide))
            throw Refused("be released");

        Status = VehicleStatus.Available;
        RideId = null;
        ReservedUntil = null;
    }

    /// <summary>Takes a vehicle that no ride holds out for maintenance.</summary>
    /// <exception cref="BusinessException">The vehicle is neither available nor unavailable.</exception>
    public void PutInMaintenance()
    {
        if (Status is not (VehicleStatus.Available or VehicleStatus.Unavailable))
            throw Refused("be put in maintenance");

        Status = VehicleStatus.Maintenance;
    }

    /// <summary>Stops offering an available vehicle to riders.</summary>
    /// <exception cref="BusinessException">The vehicle is not available.</exception>
    public void MarkUnavailable()
    {
        if (Status != VehicleStatus.Available)
            throw Refused("be marked as unavailable");

        Status = VehicleStatus.Unavailable;
    }

    /// <summary>Offers a vehicle again after maintenance or unavailability.</summary>
    /// <exception cref="BusinessException">The vehicle is neither in maintenance nor unavailable.</exception>
    public void Activate()
    {
        if (Status is not (VehicleStatus.Maintenance or VehicleStatus.Unavailable))
            throw Refused("be activated");

        Status = VehicleStatus.Available;
    }

    private BusinessException Refused(string action) =>
        new($"Vehicle '{Id}' cannot {action} while its status is {Status}");
}
