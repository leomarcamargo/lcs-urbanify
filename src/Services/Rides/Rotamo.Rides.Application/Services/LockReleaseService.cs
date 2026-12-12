using Medallion.Threading;
using Microsoft.Extensions.Logging;
using Rotamo.Rides.Application.Services.Abstractions;

namespace Rotamo.Rides.Application.Services;

/// <summary>The implementation of <see cref="ILockReleaseService"/> that logs a failed release.</summary>
/// <param name="logger">Where a failed release is logged.</param>
public sealed partial class LockReleaseService(ILogger<LockReleaseService> logger) : ILockReleaseService
{
    /// <inheritdoc />
    public async ValueTask TryReleaseAsync(IDistributedSynchronizationHandle distributedSynchronizationHandle)
    {
        ArgumentNullException.ThrowIfNull(distributedSynchronizationHandle);

        try
        {
            await distributedSynchronizationHandle.DisposeAsync();
        }
        catch (Exception exception)
        {
            LogReleaseFailed(logger, exception);
        }
    }

    [LoggerMessage(
        Level = LogLevel.Warning,
        Message = "A ride start lock could not be released and will expire on its own")]
    private static partial void LogReleaseFailed(
        ILogger logger,
        Exception exception);
}
