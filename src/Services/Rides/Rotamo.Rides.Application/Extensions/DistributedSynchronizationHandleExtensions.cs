using Medallion.Threading;
using Microsoft.Extensions.Logging;

namespace Rotamo.Rides.Application.Extensions;

/// <summary>Releasing of distributed lock handles.</summary>
public static partial class DistributedSynchronizationHandleExtensions
{
    /// <summary>
    /// Releases a lock without throwing. A failed release must not hide the outcome of the operation: the lock
    /// expires on its own, and the database holds the rule meanwhile.
    /// </summary>
    /// <param name="distributedSynchronizationHandle">The handle to release.</param>
    /// <param name="logger">Where a failed release is logged.</param>
    /// <returns>A task that completes when the release was attempted.</returns>
    public static async ValueTask ReleaseQuietlyAsync(
        this IDistributedSynchronizationHandle distributedSynchronizationHandle,
        ILogger logger)
    {
        ArgumentNullException.ThrowIfNull(distributedSynchronizationHandle);
        ArgumentNullException.ThrowIfNull(logger);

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
