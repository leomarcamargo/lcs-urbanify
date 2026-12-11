using FluentValidation;

namespace Rotamo.Fleet.Application.Commands.CreateVehicle;

/// <summary>The input rules of <see cref="CreateVehicleCommand"/>.</summary>
public sealed class CreateVehicleCommandValidator : AbstractValidator<CreateVehicleCommand>
{
    /// <summary>Declares the rules.</summary>
    public CreateVehicleCommandValidator()
    {
        // The maximum lengths are those of the database columns.
        RuleFor(command => command.Plate).NotEmpty().MaximumLength(15);
        RuleFor(command => command.Model).NotEmpty().MaximumLength(100);
        RuleFor(command => command.Category).IsInEnum();
        RuleFor(command => command.EnergyType).IsInEnum();
    }
}
