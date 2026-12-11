using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Rotamo.Setup.Abstractions;

namespace Rotamo.Setup.Runners;

/// <summary>Runs the setup steps in order and stops the host, with exit code 0 on success and 1 on failure.</summary>
/// <param name="setupSteps">The steps, in the order they run.</param>
/// <param name="hostApplicationLifetime">Used to stop the host when the run ends.</param>
/// <param name="logger">The logger.</param>
internal sealed partial class SetupRunner(
    IEnumerable<ISetupStep> setupSteps,
    IHostApplicationLifetime hostApplicationLifetime,
    ILogger<SetupRunner> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            foreach (var setupStep in setupSteps)
            {
                LogStarting(logger, setupStep.Name);
                await setupStep.RunAsync(stoppingToken);
            }

            LogCompleted(logger);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            Environment.ExitCode = 1;
        }
#pragma warning disable CA1031 // The run must report any failure as a non-zero exit code instead of crashing the host.
        catch (Exception exception)
#pragma warning restore CA1031
        {
            LogFailed(logger, exception);
            Environment.ExitCode = 1;
        }
        finally
        {
            hostApplicationLifetime.StopApplication();
        }
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Setup step started: {Step}.")]
    private static partial void LogStarting(
        ILogger logger,
        string step);

    [LoggerMessage(Level = LogLevel.Information, Message = "Setup completed.")]
    private static partial void LogCompleted(ILogger logger);

    [LoggerMessage(Level = LogLevel.Critical, Message = "Setup failed.")]
    private static partial void LogFailed(
        ILogger logger,
        Exception exception);
}
