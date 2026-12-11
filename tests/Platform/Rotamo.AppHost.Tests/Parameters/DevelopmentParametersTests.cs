using Aspire.Hosting.ApplicationModel;
using Aspire.Hosting.Testing;
using Microsoft.Extensions.Configuration;
using Rotamo.AppHost.Profiles;
using Shouldly;

namespace Rotamo.AppHost.Tests.Parameters;

public sealed class DevelopmentParametersTests
{
    [Fact]
    public async Task Parameters_ShouldHaveADevelopmentValueExactlyWhenThereIsNoGeneratedDefault()
    {
        // The model is only built, never started, so Docker is not needed.
        await using var builder = await DistributedApplicationTestingBuilder.CreateAsync(
            typeof(RunProfiles),
            TestContext.Current.CancellationToken);

        var required = builder.Resources
            .OfType<ParameterResource>()
            .Where(parameter => parameter.Default is null)
            .Select(parameter => parameter.Name)
            .ToList();

        // Only the versioned file is read: user secrets of the machine would hide a missing value.
        var values = new ConfigurationBuilder()
            .AddJsonFile(Path.Combine(builder.AppHostDirectory, "appsettings.Development.json"))
            .Build()
            .GetSection("Parameters")
            .GetChildren()
            .Where(entry => !string.IsNullOrWhiteSpace(entry.Value))
            .Select(entry => entry.Key)
            .ToList();

        required.ShouldNotBeEmpty();
        values.ShouldBe(required, ignoreOrder: true);
    }
}
