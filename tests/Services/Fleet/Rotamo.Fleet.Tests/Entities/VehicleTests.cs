using Microsoft.Extensions.Time.Testing;
using Rotamo.Domain.Core.Exceptions;
using Rotamo.Fleet.Domain.Entities;
using Rotamo.Fleet.Domain.Enums;
using Shouldly;

namespace Rotamo.Fleet.Tests.Entities;

public sealed class VehicleTests
{
    private readonly FakeTimeProvider _timeProvider = new(new DateTimeOffset(2026, 1, 15, 12, 0, 0, TimeSpan.Zero));

    private DateTimeOffset Deadline => _timeProvider.GetUtcNow().AddMinutes(5);

    [Fact]
    public void Create_ShouldReturnAnAvailableVehicle()
    {
        var vehicle = Vehicle.Create("ABC-1234", "Compact", VehicleCategory.Economy, EnergyType.Electric);

        vehicle.Id.ShouldNotBe(Guid.Empty);
        vehicle.Plate.ShouldBe("ABC-1234");
        vehicle.Model.ShouldBe("Compact");
        vehicle.Category.ShouldBe(VehicleCategory.Economy);
        vehicle.EnergyType.ShouldBe(EnergyType.Electric);
        vehicle.Status.ShouldBe(VehicleStatus.Available);
        vehicle.RideId.ShouldBeNull();
        vehicle.ReservedUntil.ShouldBeNull();
    }

    [Theory]
    [InlineData(default(VehicleCategory), EnergyType.Electric)]
    [InlineData(VehicleCategory.Economy, default(EnergyType))]
    public void Create_WhenTheCategoryOrEnergyTypeIsUndefined_ShouldThrow(
        VehicleCategory category,
        EnergyType energyType)
    {
        Should.Throw<ArgumentOutOfRangeException>(() => Vehicle.Create("ABC-1234", "Compact", category, energyType));
    }

    [Fact]
    public void Reserve_WhenTheVehicleIsAvailable_ShouldHoldItForTheRide()
    {
        var vehicle = VehicleIn(VehicleStatus.Available);
        var rideId = Guid.CreateVersion7();
        var until = Deadline;

        vehicle.Reserve(rideId, until, _timeProvider);

        vehicle.Status.ShouldBe(VehicleStatus.Reserved);
        vehicle.RideId.ShouldBe(rideId);
        vehicle.ReservedUntil.ShouldBe(until);
    }

    [Theory]
    [InlineData(VehicleStatus.Reserved)]
    [InlineData(VehicleStatus.InRide)]
    [InlineData(VehicleStatus.Maintenance)]
    [InlineData(VehicleStatus.Unavailable)]
    public void Reserve_WhenTheVehicleIsNotAvailable_ShouldRefuseAndChangeNothing(VehicleStatus status) =>
        ShouldRefuse(status, vehicle => vehicle.Reserve(Guid.CreateVersion7(), Deadline, _timeProvider));

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Reserve_WhenTheDeadlineIsNotInTheFuture_ShouldThrow(int seconds)
    {
        var vehicle = VehicleIn(VehicleStatus.Available);
        var until = _timeProvider.GetUtcNow().AddSeconds(seconds);

        Should.Throw<ArgumentOutOfRangeException>(() => vehicle.Reserve(Guid.CreateVersion7(), until, _timeProvider));

        vehicle.Status.ShouldBe(VehicleStatus.Available);
    }

    [Fact]
    public void Reserve_WhenNoRideIsGiven_ShouldThrow()
    {
        var vehicle = VehicleIn(VehicleStatus.Available);

        Should.Throw<ArgumentException>(() => vehicle.Reserve(Guid.Empty, Deadline, _timeProvider));

        vehicle.Status.ShouldBe(VehicleStatus.Available);
    }

    [Fact]
    public void ConfirmRide_WhenTheVehicleIsReserved_ShouldPutItInRide()
    {
        var vehicle = VehicleIn(VehicleStatus.Reserved);
        var rideId = vehicle.RideId;

        vehicle.ConfirmRide();

        vehicle.Status.ShouldBe(VehicleStatus.InRide);
        vehicle.RideId.ShouldBe(rideId);
        vehicle.ReservedUntil.ShouldBeNull();
    }

    [Theory]
    [InlineData(VehicleStatus.Available)]
    [InlineData(VehicleStatus.InRide)]
    [InlineData(VehicleStatus.Maintenance)]
    [InlineData(VehicleStatus.Unavailable)]
    public void ConfirmRide_WhenTheVehicleIsNotReserved_ShouldRefuseAndChangeNothing(VehicleStatus status) =>
        ShouldRefuse(status, vehicle => vehicle.ConfirmRide());

    [Theory]
    [InlineData(VehicleStatus.Reserved)]
    [InlineData(VehicleStatus.InRide)]
    public void Release_WhenARideHoldsTheVehicle_ShouldMakeItAvailable(VehicleStatus status)
    {
        var vehicle = VehicleIn(status);

        vehicle.Release();

        vehicle.Status.ShouldBe(VehicleStatus.Available);
        vehicle.RideId.ShouldBeNull();
        vehicle.ReservedUntil.ShouldBeNull();
    }

    [Theory]
    [InlineData(VehicleStatus.Available)]
    [InlineData(VehicleStatus.Maintenance)]
    [InlineData(VehicleStatus.Unavailable)]
    public void Release_WhenNoRideHoldsTheVehicle_ShouldRefuseAndChangeNothing(VehicleStatus status) =>
        ShouldRefuse(status, vehicle => vehicle.Release());

    [Theory]
    [InlineData(VehicleStatus.Available)]
    [InlineData(VehicleStatus.Unavailable)]
    public void PutInMaintenance_WhenTheVehicleIsIdle_ShouldPutItInMaintenance(VehicleStatus status)
    {
        var vehicle = VehicleIn(status);

        vehicle.PutInMaintenance();

        vehicle.Status.ShouldBe(VehicleStatus.Maintenance);
    }

    [Theory]
    [InlineData(VehicleStatus.Reserved)]
    [InlineData(VehicleStatus.InRide)]
    [InlineData(VehicleStatus.Maintenance)]
    public void PutInMaintenance_WhenTheVehicleIsHeldOrAlreadyThere_ShouldRefuseAndChangeNothing(VehicleStatus status) =>
        ShouldRefuse(status, vehicle => vehicle.PutInMaintenance());

    [Fact]
    public void MarkUnavailable_WhenTheVehicleIsAvailable_ShouldMakeItUnavailable()
    {
        var vehicle = VehicleIn(VehicleStatus.Available);

        vehicle.MarkUnavailable();

        vehicle.Status.ShouldBe(VehicleStatus.Unavailable);
    }

    [Theory]
    [InlineData(VehicleStatus.Reserved)]
    [InlineData(VehicleStatus.InRide)]
    [InlineData(VehicleStatus.Maintenance)]
    [InlineData(VehicleStatus.Unavailable)]
    public void MarkUnavailable_WhenTheVehicleIsNotAvailable_ShouldRefuseAndChangeNothing(VehicleStatus status) =>
        ShouldRefuse(status, vehicle => vehicle.MarkUnavailable());

    [Theory]
    [InlineData(VehicleStatus.Maintenance)]
    [InlineData(VehicleStatus.Unavailable)]
    public void Activate_WhenTheVehicleIsOutOfTheOffer_ShouldMakeItAvailable(VehicleStatus status)
    {
        var vehicle = VehicleIn(status);

        vehicle.Activate();

        vehicle.Status.ShouldBe(VehicleStatus.Available);
    }

    [Theory]
    [InlineData(VehicleStatus.Available)]
    [InlineData(VehicleStatus.Reserved)]
    [InlineData(VehicleStatus.InRide)]
    public void Activate_WhenTheVehicleIsOfferedOrHeld_ShouldRefuseAndChangeNothing(VehicleStatus status) =>
        ShouldRefuse(status, vehicle => vehicle.Activate());

    private void ShouldRefuse(
        VehicleStatus status,
        Action<Vehicle> transition)
    {
        var vehicle = VehicleIn(status);
        var rideId = vehicle.RideId;
        var reservedUntil = vehicle.ReservedUntil;

        Should.Throw<BusinessException>(() => transition(vehicle));

        vehicle.Status.ShouldBe(status);
        vehicle.RideId.ShouldBe(rideId);
        vehicle.ReservedUntil.ShouldBe(reservedUntil);
    }

    // Reaches each status through the transitions, as the application would.
    private Vehicle VehicleIn(VehicleStatus status)
    {
        var vehicle = Vehicle.Create("ABC-1234", "Compact", VehicleCategory.Economy, EnergyType.Electric);

        switch (status)
        {
            case VehicleStatus.Reserved:
                vehicle.Reserve(Guid.CreateVersion7(), Deadline, _timeProvider);
                break;

            case VehicleStatus.InRide:
                vehicle.Reserve(Guid.CreateVersion7(), Deadline, _timeProvider);
                vehicle.ConfirmRide();
                break;

            case VehicleStatus.Maintenance:
                vehicle.PutInMaintenance();
                break;

            case VehicleStatus.Unavailable:
                vehicle.MarkUnavailable();
                break;
        }

        vehicle.Status.ShouldBe(status);
        return vehicle;
    }
}
