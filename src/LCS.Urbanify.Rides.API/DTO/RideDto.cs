using LCS.Urbanify.Rides.API.Domain.Entities;

namespace LCS.Urbanify.Rides.API.DTO;

public record RideDto
{
    public Guid Id { get; set; }
    public Guid VehicleId { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? FinishedAt { get; set; }
    public RideStatus Status { get; set; }
}