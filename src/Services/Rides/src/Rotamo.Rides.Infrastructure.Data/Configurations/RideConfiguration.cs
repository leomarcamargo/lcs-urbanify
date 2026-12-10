using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rotamo.Infrastructure.Persistence.Configurations;
using Rotamo.Rides.Domain.Entities;

namespace Rotamo.Rides.Infrastructure.Data.Configurations;

/// <summary>Maps <see cref="Ride"/>.</summary>
internal sealed class RideConfiguration : EntityConfiguration<Ride>
{
    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<Ride> builder)
    {
        builder.ToTable("Rides");
        builder.HasKey(ride => ride.Id);
        builder.Property(ride => ride.Id).ValueGeneratedNever();
        builder.Property(ride => ride.VehicleId).IsRequired();
        builder.Property(ride => ride.StartedAt).IsRequired();
        builder.Property(ride => ride.FinishedAt);
        builder.Property(ride => ride.Status).IsRequired();
    }
}
