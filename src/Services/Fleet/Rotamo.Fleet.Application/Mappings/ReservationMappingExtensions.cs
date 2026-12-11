using Rotamo.Fleet.Application.Dtos;
using Rotamo.Fleet.Domain.Entities;

namespace Rotamo.Fleet.Application.Mappings;

/// <summary>Maps reservations to what the use cases return.</summary>
internal static class ReservationMappingExtensions
{
    /// <summary>Maps a reservation.</summary>
    /// <param name="reservation">The reservation.</param>
    /// <returns>The DTO.</returns>
    public static ReservationDto ToDto(this Reservation reservation) =>
        new(reservation.RideId, reservation.VehicleId, reservation.ExpiresAt);
}
