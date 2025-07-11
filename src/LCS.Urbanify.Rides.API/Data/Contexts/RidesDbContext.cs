using LCS.Urbanify.Core.LIB.Data.Interceptors;
using LCS.Urbanify.Rides.API.Data.Configurations;
using LCS.Urbanify.Rides.API.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LCS.Urbanify.Rides.API.Data.Contexts;

public class RidesDbContext(DbContextOptions<RidesDbContext> options) : DbContext(options)
{
    public DbSet<Ride> Rides { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Ride>(new RideConfiguration().Configure);

        modelBuilder.HasDefaultSchema("domain");
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.AddInterceptors(new AuditSaveChangesInterceptor());
    }
}