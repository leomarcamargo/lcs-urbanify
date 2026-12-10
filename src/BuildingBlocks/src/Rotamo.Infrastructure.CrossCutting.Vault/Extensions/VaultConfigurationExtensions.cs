using Microsoft.Extensions.Configuration;
using Rotamo.Infrastructure.CrossCutting.Vault.Configurations;
using Rotamo.Infrastructure.CrossCutting.Vault.Options;
using Rotamo.Infrastructure.CrossCutting.Vault.Readers;

namespace Rotamo.Infrastructure.CrossCutting.Vault.Extensions;

/// <summary>Adds the vault as a configuration source.</summary>
public static class VaultConfigurationExtensions
{
    /// <summary>
    /// Adds secrets from OpenBao/Vault, using the settings in the <c>Vault</c> section of the configuration built so
    /// far. With <c>Vault:Enabled</c> false or missing, nothing is added and user secrets keep working.
    /// </summary>
    /// <param name="builder">The configuration builder, with the <c>Vault</c> section already added.</param>
    /// <param name="reloadFailed">Called when a periodic reload fails, for example to log it.</param>
    /// <returns>The same builder, for chaining.</returns>
    public static IConfigurationBuilder AddVault(
        this IConfigurationBuilder builder,
        Action<Exception>? reloadFailed = null)
    {
        ArgumentNullException.ThrowIfNull(builder);

        var options = ReadOptions(builder.Build().GetSection(VaultOptions.SectionName));
        if (!options.Enabled)
        {
            return builder;
        }

        return builder.Add(new VaultConfigurationSource(options, new VaultSharpSecretReader(options)) { ReloadFailed = reloadFailed });
    }

    private static VaultOptions ReadOptions(IConfigurationSection section)
    {
        var options = new VaultOptions
        {
            Enabled = bool.TryParse(section["Enabled"], out var enabled) && enabled,
            Address = section["Address"] ?? string.Empty,
            RoleId = section["RoleId"] ?? string.Empty,
            SecretId = section["SecretId"] ?? string.Empty,
        };

        if (!string.IsNullOrWhiteSpace(section["MountPoint"]))
        {
            options.MountPoint = section["MountPoint"]!;
        }

        if (TimeSpan.TryParse(section["ReloadInterval"], System.Globalization.CultureInfo.InvariantCulture, out var interval))
        {
            options.ReloadInterval = interval;
        }

        foreach (var path in section.GetSection("Paths").GetChildren().Select(child => child.Value))
        {
            if (!string.IsNullOrWhiteSpace(path))
            {
                options.Paths.Add(path);
            }
        }

        if (options.Enabled && (options.Address.Length == 0 || options.RoleId.Length == 0 || options.SecretId.Length == 0))
        {
            throw new InvalidOperationException("Vault is enabled but Vault:Address, Vault:RoleId or Vault:SecretId is missing.");
        }

        return options;
    }
}
