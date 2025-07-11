namespace LCS.Urbanify.Rides.API.Client.Vehicles.DTO;

public record UpdateVehicleStatusDto
{
    public VehicleStatusDto Status { get; set; }
}