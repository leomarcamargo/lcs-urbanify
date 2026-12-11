using Rotamo.Infrastructure.CrossCutting.Vault.Abstractions;


namespace Rotamo.BuildingBlocks.Tests.Fakes;

internal sealed class FakeReader : IVaultSecretReader
{
    private readonly Dictionary<string, Dictionary<string, string?>> _secrets = [];

    public Exception? Failure { get; set; }

    public void Set(
        string path,
        params (string Key, string Value)[] values) =>
        _secrets[path] = values.ToDictionary(v => v.Key, v => (string?)v.Value);

    public Task<IReadOnlyDictionary<string, string?>> ReadAsync(
        string mountPoint,
        string path,
        CancellationToken cancellationToken)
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
