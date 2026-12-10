using System.Text.RegularExpressions;

namespace Rotamo.Setup.Databases;

internal static partial class SqlIdentifier
{
    [GeneratedRegex("^[a-z][a-z0-9-]{0,62}$")]
    private static partial Regex Pattern();

    /// <summary>Rejects a name that is not a plain lower-case identifier, so it is safe to quote into a script.</summary>
    public static string Validate(string name)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);

        return Pattern().IsMatch(name)
            ? name
            : throw new ArgumentException($"'{name}' is not a valid database or login name.", nameof(name));
    }
}
