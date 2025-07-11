using LCS.Urbanify.Core.LIB.Data.Configurations;
using LCS.Urbanify.Vehicles.API.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LCS.Urbanify.Vehicles.API.Data.Configurations;

public class VehicleConfiguration : EntityConfiguration<Vehicle>
{
    public override void Configure(EntityTypeBuilder<Vehicle> builder)
    {
        base.Configure(builder);

        builder.ToTable("Vehicles");

        builder.Property(v => v.Plate)
            .IsRequired()
            .HasMaxLength(15);

        builder.HasIndex(v => v.Plate)
            .IsUnique();

        builder.Property(v => v.Status)
            .IsRequired();
    }
}