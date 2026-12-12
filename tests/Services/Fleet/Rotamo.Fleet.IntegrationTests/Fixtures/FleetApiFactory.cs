using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using Rotamo.Fleet.Infrastructure.Data.Contexts;
using Testcontainers.MsSql;

namespace Rotamo.Fleet.IntegrationTests.Fixtures;

/// <summary>Hosts the Fleet API against a SQL Server container. Requires Docker.</summary>
public sealed class FleetApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly MsSqlContainer _msSqlContainer = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2025-CU9-ubuntu-24.04").Build();

    /// <summary>The clock of the API. It only moves when a test advances it, and so does the expiry job.</summary>
    public FakeTimeProvider TimeProvider { get; } = new(System.TimeProvider.System.GetUtcNow());

    public async ValueTask InitializeAsync()
    {
        await _msSqlContainer.StartAsync();

        // The API never migrates (Rotamo.Setup does), so the test applies the migrations itself.
        await using var scope = Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<FleetDbContext>().Database.MigrateAsync();
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        await _msSqlContainer.DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        var connectionString = new SqlConnectionStringBuilder(_msSqlContainer.GetConnectionString()) { InitialCatalog = "fleet-db" };
        builder.UseSetting("ConnectionStrings:fleet-db", connectionString.ConnectionString);
        builder.ConfigureTestServices(services => services.AddSingleton<TimeProvider>(TimeProvider));
    }
}
