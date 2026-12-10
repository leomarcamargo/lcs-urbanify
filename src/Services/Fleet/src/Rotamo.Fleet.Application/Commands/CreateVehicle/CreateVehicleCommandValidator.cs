using FluentValidation;

namespace Rotamo.Fleet.Application.Commands.CreateVehicle;

/// <summary>The input rules of <see cref="CreateVehicleCommand"/>.</summary>
public sealed class CreateVehicleCommandValidator : AbstractValidator<CreateVehicleCommand>
{
    /// <summary>Declares the rules.</summary>
    public CreateVehicleCommandValidator()
    {
        // 15 is the length of the database column.
        RuleFor(command => command.Plate).NotEmpty().MaximumLength(15);
        RuleFor(command => command.Status).IsInEnum();
    }
}
