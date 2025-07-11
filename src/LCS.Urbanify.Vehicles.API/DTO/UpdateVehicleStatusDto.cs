using LCS.Urbanify.Vehicles.API.Domain.Entities;

namespace LCS.Urbanify.Vehicles.API.DTO;

public record UpdateVehicleStatusDto
{
    public VehicleStatus Status { get; set; }
}