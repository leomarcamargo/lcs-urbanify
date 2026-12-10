using FluentValidation;
using Mediator;

namespace Rotamo.Application.Core.Behaviors;

/// <summary>Runs the validators of a message before its handler, so no handler receives invalid input.</summary>
/// <typeparam name="TMessage">The command or query.</typeparam>
/// <typeparam name="TResponse">The result of the handler.</typeparam>
/// <param name="validators">The validators registered for the message.</param>
public sealed class ValidationBehavior<TMessage, TResponse>(IEnumerable<IValidator<TMessage>> validators)
    : IPipelineBehavior<TMessage, TResponse>
    where TMessage : IMessage
{
    /// <inheritdoc />
    public async ValueTask<TResponse> Handle(
        TMessage message,
        MessageHandlerDelegate<TMessage, TResponse> next,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(next);

        var context = new ValidationContext<TMessage>(message);
        var results = await Task
            .WhenAll(validators.Select(validator => validator.ValidateAsync(context, cancellationToken)))
            .ConfigureAwait(false);
        var failures = results.SelectMany(result => result.Errors).ToList();

        if (failures.Count > 0)
        {
            throw new ValidationException(failures);
        }

        return await next(message, cancellationToken).ConfigureAwait(false);
    }
}
