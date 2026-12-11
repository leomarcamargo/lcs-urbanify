namespace Rotamo.Infrastructure.CrossCutting.Vault.Abstractions;

/// <summary>Reads key/value secrets from the vault. It exists so the configuration provider can be tested without a server.</summary>
public interface IVaultSecretReader : IDisposable
{
    /// <summary>Reads the latest version of one KV v2 secret.</summary>
    /// <param name="mountPoint">The KV mount point.</param>
    /// <param name="path">The secret path inside the mount.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The secret data, with values converted to strings.</returns>
    Task<IReadOnlyDictionary<string, string?>> ReadAsync(
        string mountPoint,
        string path,
        CancellationToken cancellationToken);
}
