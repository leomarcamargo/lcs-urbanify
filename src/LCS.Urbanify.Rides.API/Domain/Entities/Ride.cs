using LCS.Urbanify.Core.LIB.Domain.Abstractions;

namespace LCS.Urbanify.Rides.API.Domain.Entities;

public class Ride : BaseEntity
{
    public Guid VehicleId { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? FinishedAt { get; set; }
    public RideStatus Status { get; set; }
}