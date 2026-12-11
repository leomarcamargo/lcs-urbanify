using Mediator;
using Microsoft.Extensions.Options;
using Rotamo.Fleet.Application.Commands.ReleaseExpiredReservations;
using Rotamo.Fleet.Application.Options;

namespace Rotamo.Fleet.API.Jobs;

/// <summary>
/// Releases the expired reservations at a fixed interval. Several instances may run at once: the version of each
/// vehicle lets only one of them release it.
/// </summary>
/// <param name="serviceScopeFactory">Creates a scope for each run.</param>
/// <param name="reservationOptions">How often to run.</param>
/// <param name="timeProvider">The clock.</param>
/// <param name="logger">The logger.</param>
internal sealed partial class ReservationExpiryJob(
    IServiceScopeFactory serviceScopeFactory,
    IOptions<ReservationOptions> reservationOptions,
    TimeProvider timeProvider,
    ILogger<ReservationExpiryJob> logger)
    : BackgroundService
{
    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var periodicTimer = new PeriodicTimer(reservationOptions.Value.SweepInterval, timeProvider);

        while (await periodicTimer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                await using var scope = serviceScopeFactory.CreateAsyncScope();
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                var released = await mediator.Send(new ReleaseExpiredReservationsCommand(), stoppingToken);

                if (released > 0)
                    LogReleased(released);
            }
            catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
            {
                // A failed run must not stop the service; the next one tries again.
                LogRunFailed(exception);
            }
        }
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Released {Count} expired reservations")]
    private partial void LogReleased(int count);

    [LoggerMessage(Level = LogLevel.Error, Message = "Could not release the expired reservations")]
    private partial void LogRunFailed(Exception exception);
}
