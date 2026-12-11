using System.Globalization;
using Rotamo.Infrastructure.CrossCutting.Vault.Abstractions;
using Rotamo.Infrastructure.CrossCutting.Vault.Options;
using VaultSharp;
using VaultSharp.V1.AuthMethods.AppRole;

namespace Rotamo.Infrastructure.CrossCutting.Vault.Readers;

/// <summary>An <see cref="IVaultSecretReader"/> over VaultSharp that logs in with AppRole; VaultSharp renews the token.</summary>
public sealed class VaultSharpSecretReader : IVaultSecretReader
{
    private readonly VaultClient _vaultClient;

    /// <summary>Creates a reader for the vault described by <paramref name="vaultOptions"/>.</summary>
    /// <param name="vaultOptions">The vault address and AppRole credentials.</param>
    public VaultSharpSecretReader(VaultOptions vaultOptions)
    {
        ArgumentNullException.ThrowIfNull(vaultOptions);

        var authMethod = new AppRoleAuthMethodInfo(vaultOptions.RoleId, vaultOptions.SecretId);
        _vaultClient = new VaultClient(new VaultClientSettings(vaultOptions.Address, authMethod));
    }

    /// <inheritdoc />
    public async Task<IReadOnlyDictionary<string, string?>> ReadAsync(
        string mountPoint,
        string path,
        CancellationToken cancellationToken)
    {
        var secret = await _vaultClient.V1.Secrets.KeyValue.V2
            .ReadSecretAsync(path, mountPoint: mountPoint).WaitAsync(cancellationToken);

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
