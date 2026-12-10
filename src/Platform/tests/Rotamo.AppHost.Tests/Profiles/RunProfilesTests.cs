using Rotamo.AppHost.Enums;
using Rotamo.AppHost.Profiles;
using Shouldly;

namespace Rotamo.AppHost.Tests.Profiles;

public sealed class RunProfilesTests
{
    [Fact]
    public void Starts_everything_when_no_profile_is_given()
    {
        var profile = RunProfiles.FromArguments([]);

        profile.Name.ShouldBe(RunProfiles.All);
        profile.Services.ShouldBe(["fleet", "rides"]);
        profile.Resources.ShouldBe(Enum.GetValues<AppHostResource>(), ignoreOrder: true);
    }

    [Fact]
    public void Fleet_profile_starts_only_fleet_with_its_storage()
    {
        var profile = RunProfiles.Resolve("fleet");

        profile.Services.ShouldBe(["fleet"]);
        profile.Resources.ShouldBe(
            [AppHostResource.Redis, AppHostResource.Storage, AppHostResource.Keycloak, AppHostResource.OpenBao],
            ignoreOrder: true);
    }

    [Fact]
    public void Rides_profile_brings_fleet_first_and_no_storage()
    {
        var profile = RunProfiles.Resolve("rides");

        profile.Services.ShouldBe(["fleet", "rides"]);
        profile.Resources.ShouldBe(
            [AppHostResource.Redis, AppHostResource.Keycloak, AppHostResource.OpenBao],
            ignoreOrder: true);
    }

    [Theory]
    [InlineData("--profile", "rides")]
    [InlineData("--profile", "Rides")]
    [InlineData("--profile=rides")]
    public void Reads_the_profile_from_the_command_line(params string[] args) =>
        RunProfiles.FromArguments(args).Name.ShouldBe("rides");

    [Theory]
    [InlineData("--profile", "billing")]
    [InlineData("--profile=")]
    [InlineData("--profile")]
    public void Rejects_an_unknown_or_missing_profile_listing_the_valid_ones(params string[] args) =>
        Should.Throw<ArgumentException>(() => RunProfiles.FromArguments(args)).Message.ShouldContain("rides");
}
