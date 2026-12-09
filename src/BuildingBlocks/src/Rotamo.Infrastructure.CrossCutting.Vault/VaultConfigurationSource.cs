using Microsoft.Extensions.Configuration;

namespace Rotamo.Infrastructure.CrossCutting.Vault;

/// <summary>Configuration source that loads secrets from the vault.</summary>
/// <param name="options">The vault settings.</param>
/// <param name="reader">The secret reader.</param>
public sealed class VaultConfigurationSource(VaultOptions options, IVaultSecretReader reader) : IConfigurationSource
{
    /// <summary>Gets or sets a callback invoked when a periodic reload fails. The previous values stay in place.</summary>
    public Action<Exception>? ReloadFailed { get; set; }

    /// <inheritdoc />
    public IConfigurationProvider Build(IConfigurationBuilder builder) => new VaultConfigurationProvider(options, reader, ReloadFailed);
}
