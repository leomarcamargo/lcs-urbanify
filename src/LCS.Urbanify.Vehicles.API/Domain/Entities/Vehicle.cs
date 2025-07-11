using LCS.Urbanify.Core.LIB.Domain.Abstractions;

namespace LCS.Urbanify.Vehicles.API.Domain.Entities;

public class Vehicle : BaseEntity
{
    public required string Plate { get; set; }
    public VehicleStatus Status { get; set; }
}