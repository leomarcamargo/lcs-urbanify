using FluentValidation;

namespace Rotamo.Fleet.Application.Commands.ReserveVehicle;

/// <summary>The input rules of <see cref="ReserveVehicleCommand"/>.</summary>
public sealed class ReserveVehicleCommandValidator : AbstractValidator<ReserveVehicleCommand>
{
    /// <summary>Declares the rules.</summary>
    public ReserveVehicleCommandValidator()
    {
        // The error names what the caller sends: the Idempotency-Key header.
        RuleFor(command => command.RideId).NotEmpty().OverridePropertyName("idempotencyKey").WithName("Idempotency-Key");
    }
}
