using System.ComponentModel.DataAnnotations;

namespace Rotamo.Setup.Options;

/// <summary>The credentials of one service login.</summary>
public sealed class LoginOptions
{
    /// <summary>The login password.</summary>
    [Required]
    [MinLength(12)]
    public string Password { get; init; } = string.Empty;
}
