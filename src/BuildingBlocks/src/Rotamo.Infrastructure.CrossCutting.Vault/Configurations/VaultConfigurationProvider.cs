using Microsoft.Extensions.Configuration;
using Rotamo.Infrastructure.CrossCutting.Vault.Abstractions;
using Rotamo.Infrastructure.CrossCutting.Vault.Options;

namespace Rotamo.Infrastructure.CrossCutting.Vault.Configurations;

/// <summary>
/// Loads the configured vault secrets as configuration values and reloads them periodically. The first load fails the
/// application start when the vault is unreachable; later failures keep the previous values.
/// </summary>
public sealed class VaultConfigurationProvider : ConfigurationProvider, IDisposable
{
    private readonly VaultOptions _options;
    private readonly IVaultSecretReader _reader;
    private readonly Action<Exception>? _reloadFailed;
    private readonly CancellationTokenSource _stop = new();
    private bool _reloadStarted;

    /// <summary>Creates the provider.</summary>
    /// <param name="options">The vault settings.</param>
    /// <param name="reader">The secret reader.</param>
    /// <param name="reloadFailed">Called when a periodic reload fails.</param>
    public VaultConfigurationProvider(
        VaultOptions options,
        IVaultSecretReader reader,
        Action<Exception>? reloadFailed = null)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(reader);

        _options = options;
        _reader = reader;
        _reloadFailed = reloadFailed;
    }

    /// <inheritdoc />
    public override void Load()
    {
        Data = ReadAllAsync(_stop.Token).GetAwaiter().GetResult();

        if (!_reloadStarted && _options.ReloadInterval > TimeSpan.Zero)
        {
            _reloadStarted = true;
            _ = Task.Run(ReloadLoopAsync);
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _stop.Cancel();
        _stop.Dispose();
        _reader.Dispose();
    }

    private async Task<Dictionary<string, string?>> ReadAllAsync(CancellationToken cancellationToken)
    {
        var data = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);

        foreach (var path in _options.Paths)
        {
            var secret = await _reader.ReadAsync(_options.MountPoint, path, cancellationToken).ConfigureAwait(false);
            foreach (var (key, value) in secret)
            {
                data[key] = value;
            }
        }

        return data;
    }

    private async Task ReloadLoopAsync()
    {
        using var timer = new PeriodicTimer(_options.ReloadInterval);

        try
        {
            while (await timer.WaitForNextTickAsync(_stop.Token).ConfigureAwait(false))
            {
                try
                {
                    var data = await ReadAllAsync(_stop.Token).ConfigureAwait(false);
                    if (!data.OrderBy(pair => pair.Key, StringComparer.Ordinal).SequenceEqual(Data.OrderBy(pair => pair.Key, StringComparer.Ordinal)))
                    {
                        Data = data;
                        OnReload();
                    }
                }
                catch (Exception exception) when (exception is not OperationCanceledException)
                {
                    _reloadFailed?.Invoke(exception);
                }
            }
        }
        catch (OperationCanceledException)
        {
            // Disposed: the loop ends.
        }
    }
}
