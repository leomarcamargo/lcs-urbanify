using FluentValidation;

namespace Rotamo.Fleet.Application.Commands.UpdateVehicle;

/// <summary>The input rules of <see cref="UpdateVehicleCommand"/>.</summary>
public sealed class UpdateVehicleCommandValidator : AbstractValidator<UpdateVehicleCommand>
{
    /// <summary>Declares the rules.</summary>
    public UpdateVehicleCommandValidator()
    {
        // The maximum lengths are those of the database columns.
        RuleFor(command => command.Plate).NotEmpty().MaximumLength(15);
        RuleFor(command => command.Model).NotEmpty().MaximumLength(100);
        RuleFor(command => command.Category).IsInEnum();
        RuleFor(command => command.EnergyType).IsInEnum();
    }
}
