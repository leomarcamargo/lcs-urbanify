using FluentValidation;

namespace Rotamo.Fleet.Application.Commands.UpdateVehicleStatus;

/// <summary>The input rules of <see cref="UpdateVehicleStatusCommand"/>.</summary>
public sealed class UpdateVehicleStatusCommandValidator : AbstractValidator<UpdateVehicleStatusCommand>
{
    /// <summary>Declares the rules.</summary>
    public UpdateVehicleStatusCommandValidator()
    {
        RuleFor(command => command.Status).IsInEnum();
    }
}
