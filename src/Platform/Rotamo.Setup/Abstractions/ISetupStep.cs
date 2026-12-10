namespace Rotamo.Setup.Abstractions;

/// <summary>One idempotent part of the Setup run.</summary>
public interface ISetupStep
{
    /// <summary>Gets the name shown in the logs.</summary>
    string Name { get; }

    /// <summary>Runs the step. Running it again on an up-to-date environment changes nothing.</summary>
    /// <param name="cancellationToken">Cancels the step.</param>
    /// <returns>A task that completes when the step is done.</returns>
    Task RunAsync(CancellationToken cancellationToken);
}
