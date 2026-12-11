using Microsoft.Extensions.Configuration;
using Rotamo.Infrastructure.CrossCutting.Vault.Abstractions;
using Rotamo.Infrastructure.CrossCutting.Vault.Options;

namespace Rotamo.Infrastructure.CrossCutting.Vault.Configurations;

/// <summary>Configuration source that loads secrets from the vault.</summary>
/// <param name="vaultOptions">The vault settings.</param>
/// <param name="vaultSecretReader">The secret reader.</param>
public sealed class VaultConfigurationSource(
    VaultOptions vaultOptions,
    IVaultSecretReader vaultSecretReader) : IConfigurationSource
{
    /// <summary>Gets or sets a callback invoked when a periodic reload fails. The previous values stay in place.</summary>
    public Action<Exception>? ReloadFailed { get; set; }

    /// <inheritdoc />
    public IConfigurationProvider Build(IConfigurationBuilder builder) => new VaultConfigurationProvider(vaultOptions, vaultSecretReader, ReloadFailed);
}
