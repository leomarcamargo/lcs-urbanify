using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Rotamo.Rides.Infrastructure.Data.Contexts;

namespace Rotamo.Rides.Infrastructure.Data.Factories;

/// <summary>Creates the context for the <c>dotnet ef</c> tools, so adding a migration needs no running service.</summary>
internal sealed class RidesDbContextFactory : IDesignTimeDbContextFactory<RidesDbContext>
{
    /// <inheritdoc />
    public RidesDbContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<RidesDbContext>()
            .UseSqlServer("Server=localhost,14333;Database=rides-db;Integrated Security=true")
            .Options);
}
