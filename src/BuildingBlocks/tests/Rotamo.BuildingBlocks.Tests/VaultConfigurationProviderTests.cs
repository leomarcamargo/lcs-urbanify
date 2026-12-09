using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Primitives;
using Rotamo.Infrastructure.CrossCutting.Vault;
using Shouldly;

namespace Rotamo.BuildingBlocks.Tests;

public sealed class VaultConfigurationProviderTests
{
    [Fact]
    public void Load_reads_every_configured_path_and_keeps_keys_as_configuration_keys()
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
    public void Load_fails_when_the_vault_cannot_be_read()
    {
        var reader = new FakeReader { Failure = new InvalidOperationException("down") };

        using var provider = CreateProvider(reader, TimeSpan.Zero, "rotamo/rides");

        Should.Throw<InvalidOperationException>(provider.Load);
    }

    [Fact]
    public async Task Reload_picks_up_a_changed_secret_and_signals_the_change()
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
    public async Task Failed_reload_keeps_the_previous_values_and_reports_the_error()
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
    public void AddVault_adds_nothing_when_disabled()
    {
        var builder = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Vault:Enabled"] = "false", ["Local:Key"] = "from-user-secrets" });

        var sourcesBefore = builder.Sources.Count;
        builder.AddVault();

        builder.Sources.Count.ShouldBe(sourcesBefore);
        builder.Build()["Local:Key"].ShouldBe("from-user-secrets");
    }

    [Fact]
    public void AddVault_rejects_an_enabled_vault_without_credentials()
    {
        var builder = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Vault:Enabled"] = "true" });

        Should.Throw<InvalidOperationException>(() => builder.AddVault());
    }

    private static VaultOptions Options(TimeSpan reload, params string[] paths)
    {
        var options = new VaultOptions { Enabled = true, ReloadInterval = reload };
        foreach (var path in paths)
        {
            options.Paths.Add(path);
        }

        return options;
    }

    private static VaultConfigurationProvider CreateProvider(FakeReader reader, TimeSpan reload, params string[] paths) =>
        new(Options(reload, paths), reader);

    private sealed class FakeReader : IVaultSecretReader
    {
        private readonly Dictionary<string, Dictionary<string, string?>> _secrets = [];

        public Exception? Failure { get; set; }

        public void Set(string path, params (string Key, string Value)[] values) =>
            _secrets[path] = values.ToDictionary(v => v.Key, v => (string?)v.Value);

        public Task<IReadOnlyDictionary<string, string?>> ReadAsync(string mountPoint, string path, CancellationToken cancellationToken)
        {
            if (Failure is not null)
            {
                return Task.FromException<IReadOnlyDictionary<string, string?>>(Failure);
            }

            return Task.FromResult<IReadOnlyDictionary<string, string?>>(new Dictionary<string, string?>(_secrets[path]));
        }

        public void Dispose()
        {
        }
    }
}
