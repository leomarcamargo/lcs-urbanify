using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Rotamo.Fleet.Infrastructure.Data.Contexts;

namespace Rotamo.Fleet.Infrastructure.Data.Factories;

/// <summary>Creates the context for the <c>dotnet ef</c> tools, so adding a migration needs no running service.</summary>
internal sealed class FleetDbContextFactory : IDesignTimeDbContextFactory<FleetDbContext>
{
    /// <inheritdoc />
    public FleetDbContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<FleetDbContext>()
            .UseSqlServer("Server=localhost,14333;Database=fleet-db;Integrated Security=true")
            .Options);
}
