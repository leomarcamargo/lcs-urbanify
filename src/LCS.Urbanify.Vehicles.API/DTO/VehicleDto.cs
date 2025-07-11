using LCS.Urbanify.Vehicles.API.Domain.Entities;

namespace LCS.Urbanify.Vehicles.API.DTO;

public record VehicleDto
{
    public Guid Id { get; set; }
    public string Plate { get; set; }
    public VehicleStatus Status { get; set; }
}