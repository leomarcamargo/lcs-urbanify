using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Rotamo.Setup.Abstractions;
using Rotamo.Setup.Extensions;
using Shouldly;
using Testcontainers.MsSql;

namespace Rotamo.Setup.Tests.Migrations;

/// <summary>Runs the registered service migrations against a real SQL Server container. Requires Docker.</summary>
public sealed class ServiceMigrationTests : IAsyncLifetime
{
    private readonly MsSqlContainer _sql = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2025-CU9-ubuntu-24.04").Build();

    public async ValueTask InitializeAsync() => await _sql.StartAsync();

    public async ValueTask DisposeAsync() => await _sql.DisposeAsync();

    [Fact]
    public async Task MigrateAsync_ShouldCreateTheTablesOfEachServiceInItsOwnDatabase()
    {
        var builder = Host.CreateApplicationBuilder();
        builder.Configuration["ConnectionStrings:sql"] = _sql.GetConnectionString();
        builder.Configuration["ConnectionStrings:rabbitmq"] = "amqp://localhost";
        builder.AddSetup();
        using var host = builder.Build();
        var migrations = host.Services.GetServices<IServiceMigration>().ToList();

        foreach (var migration in migrations)
        {
            await migration.MigrateAsync(TestContext.Current.CancellationToken);
        }

        migrations.Select(migration => migration.Service).ShouldBe(["fleet", "rides"]);
        (await CountAsync("fleet-db", "Vehicles")).ShouldBe(1);
        (await CountAsync("rides-db", "Rides")).ShouldBe(1);
    }

    private async Task<int> CountAsync(
        string database,
        string table)
    {
        var connectionString = new SqlConnectionStringBuilder(_sql.GetConnectionString()) { InitialCatalog = database };
        await using var connection = new SqlConnection(connectionString.ConnectionString);
        await connection.OpenAsync(TestContext.Current.CancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM sys.tables WHERE name = @table AND SCHEMA_NAME(schema_id) = 'domain'";
        command.Parameters.AddWithValue("@table", table);
        return (int)(await command.ExecuteScalarAsync(TestContext.Current.CancellationToken))!;
    }
}
