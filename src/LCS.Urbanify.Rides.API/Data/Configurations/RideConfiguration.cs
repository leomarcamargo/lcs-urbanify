using LCS.Urbanify.Core.LIB.Data.Configurations;
using LCS.Urbanify.Rides.API.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LCS.Urbanify.Rides.API.Data.Configurations;

public class RideConfiguration : EntityConfiguration<Ride>
{
    public override void Configure(EntityTypeBuilder<Ride> builder)
    {
        base.Configure(builder);

        builder.ToTable("Rides");

        builder.Property(r => r.VehicleId)
            .IsRequired();

        builder.Property(r => r.StartedAt)
            .IsRequired();

        builder.Property(r => r.FinishedAt)
            .IsRequired(false);

        builder.Property(r => r.Status)
            .IsRequired();
    }
}