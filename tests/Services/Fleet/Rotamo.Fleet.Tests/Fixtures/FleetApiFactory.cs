using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Rotamo.Fleet.Infrastructure.Data.Contexts;
using Testcontainers.MsSql;

namespace Rotamo.Fleet.Tests.Fixtures;

/// <summary>Hosts the Fleet API against a SQL Server container. Requires Docker.</summary>
public sealed class FleetApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly MsSqlContainer _sqlContainer = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2025-CU9-ubuntu-24.04").Build();

    public async ValueTask InitializeAsync()
    {
        await _sqlContainer.StartAsync();

        // The API never migrates (Rotamo.Setup does), so the test applies the migrations itself.
        await using var scope = Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<FleetDbContext>().Database.MigrateAsync();
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        await _sqlContainer.DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        var connectionString = new SqlConnectionStringBuilder(_sqlContainer.GetConnectionString()) { InitialCatalog = "fleet-db" };
        builder.UseSetting("ConnectionStrings:fleet-db", connectionString.ConnectionString);
    }
}
