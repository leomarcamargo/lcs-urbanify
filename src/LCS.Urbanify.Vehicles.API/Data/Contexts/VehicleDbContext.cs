using LCS.Urbanify.Core.LIB.Data.Interceptors;
using LCS.Urbanify.Vehicles.API.Data.Configurations;
using LCS.Urbanify.Vehicles.API.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LCS.Urbanify.Vehicles.API.Data.Contexts;

public class VehiclesDbContext(DbContextOptions<VehiclesDbContext> options) : DbContext(options)
{
    public DbSet<Vehicle> Vehicles { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Vehicle>(new VehicleConfiguration().Configure);

        modelBuilder.HasDefaultSchema("domain");
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.AddInterceptors(new AuditSaveChangesInterceptor());
    }
}