using System.Globalization;
using Rotamo.Infrastructure.CrossCutting.Vault.Abstractions;
using Rotamo.Infrastructure.CrossCutting.Vault.Options;
using VaultSharp;
using VaultSharp.V1.AuthMethods.AppRole;

namespace Rotamo.Infrastructure.CrossCutting.Vault.Readers;

/// <summary>An <see cref="IVaultSecretReader"/> over VaultSharp that logs in with AppRole; VaultSharp renews the token.</summary>
public sealed class VaultSharpSecretReader : IVaultSecretReader
{
    private readonly VaultClient _client;

    /// <summary>Creates a reader for the vault described by <paramref name="options"/>.</summary>
    /// <param name="options">The vault address and AppRole credentials.</param>
    public VaultSharpSecretReader(VaultOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        var authMethod = new AppRoleAuthMethodInfo(options.RoleId, options.SecretId);
        _client = new VaultClient(new VaultClientSettings(options.Address, authMethod));
    }

    /// <inheritdoc />
    public async Task<IReadOnlyDictionary<string, string?>> ReadAsync(
        string mountPoint,
        string path,
        CancellationToken cancellationToken)
    {
        var secret = await _client.V1.Secrets.KeyValue.V2
            .ReadSecretAsync(path, mountPoint: mountPoint).WaitAsync(cancellationToken).ConfigureAwait(false);

        return secret.Data.Data.ToDictionary(
            pair => pair.Key,
            pair => Convert.ToString(pair.Value, CultureInfo.InvariantCulture),
            StringComparer.OrdinalIgnoreCase);
    }

    /// <inheritdoc />
    public void Dispose()
    {
        // VaultClient holds no unmanaged resources that need explicit release.
    }
}
