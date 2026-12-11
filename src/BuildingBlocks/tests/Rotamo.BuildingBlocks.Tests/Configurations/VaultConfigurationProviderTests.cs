using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Primitives;
using Rotamo.BuildingBlocks.Tests.Fakes;
using Rotamo.Infrastructure.CrossCutting.Vault.Configurations;
using Rotamo.Infrastructure.CrossCutting.Vault.Extensions;
using Rotamo.Infrastructure.CrossCutting.Vault.Options;
using Shouldly;

namespace Rotamo.BuildingBlocks.Tests.Configurations;

public sealed class VaultConfigurationProviderTests
{
    [Fact]
    public void Load_ShouldReadEveryConfiguredPathKeepingTheKeys()
    {
        var reader = new FakeReader();
        reader.Set("rotamo/rides", ("ConnectionStrings:Rides", "Server=x"), ("Jwt:Key", "k1"));
        reader.Set("rotamo/shared", ("Redis:Password", "p"));

        using var provider = CreateProvider(reader, TimeSpan.Zero, "rotamo/rides", "rotamo/shared");
        provider.Load();

        provider.TryGet("ConnectionStrings:Rides", out var connection).ShouldBeTrue();
        connection.ShouldBe("Server=x");
        provider.TryGet("Redis:Password", out var password).ShouldBeTrue();
        password.ShouldBe("p");
    }

    [Fact]
    public void Load_WhenTheVaultCannotBeRead_ShouldFail()
    {
        var reader = new FakeReader { Failure = new InvalidOperationException("down") };

        using var provider = CreateProvider(reader, TimeSpan.Zero, "rotamo/rides");

        Should.Throw<InvalidOperationException>(provider.Load);
    }

    [Fact]
    public async Task Load_WhenASecretChangesLater_ShouldReloadItAndSignalTheChange()
    {
        var reader = new FakeReader();
        reader.Set("rotamo/rides", ("Jwt:Key", "old"));
        using var provider = CreateProvider(reader, TimeSpan.FromMilliseconds(20), "rotamo/rides");
        var changed = new TaskCompletionSource();
        ChangeToken.OnChange(provider.GetReloadToken, () => changed.TrySetResult());
        provider.Load();

        reader.Set("rotamo/rides", ("Jwt:Key", "new"));
        await changed.Task.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken);

        provider.TryGet("Jwt:Key", out var value).ShouldBeTrue();
        value.ShouldBe("new");
    }

    [Fact]
    public async Task Load_WhenALaterReloadFails_ShouldKeepThePreviousValuesAndReportTheError()
    {
        var reader = new FakeReader();
        reader.Set("rotamo/rides", ("Jwt:Key", "kept"));
        var reported = new TaskCompletionSource<Exception>();
        using var provider = new VaultConfigurationProvider(
            Options(TimeSpan.FromMilliseconds(20), "rotamo/rides"), reader, exception => reported.TrySetResult(exception));
        provider.Load();

        reader.Failure = new InvalidOperationException("down");
        var error = await reported.Task.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken);

        error.Message.ShouldBe("down");
        provider.TryGet("Jwt:Key", out var value).ShouldBeTrue();
        value.ShouldBe("kept");
    }

    [Fact]
    public void AddVault_WhenDisabled_ShouldAddNothing()
    {
        var builder = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Vault:Enabled"] = "false", ["Local:Key"] = "from-user-secrets" });

        var sourcesBefore = builder.Sources.Count;
        builder.AddVault();

        builder.Sources.Count.ShouldBe(sourcesBefore);
        builder.Build()["Local:Key"].ShouldBe("from-user-secrets");
    }

    [Fact]
    public void AddVault_WhenEnabledWithoutCredentials_ShouldThrow()
    {
        var builder = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Vault:Enabled"] = "true" });

        Should.Throw<InvalidOperationException>(() => builder.AddVault());
    }

    private static VaultOptions Options(
        TimeSpan reload,
        params string[] paths)
    {
        var options = new VaultOptions { Enabled = true, ReloadInterval = reload };
        foreach (var path in paths)
        {
            options.Paths.Add(path);
        }

        return options;
    }

    private static VaultConfigurationProvider CreateProvider(
        FakeReader reader,
        TimeSpan reload,
        params string[] paths) =>
        new(Options(reload, paths), reader);
}
