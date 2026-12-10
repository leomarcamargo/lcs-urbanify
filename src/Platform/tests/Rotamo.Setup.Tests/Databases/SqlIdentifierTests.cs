using Rotamo.Setup.Databases;
using Shouldly;

namespace Rotamo.Setup.Tests.Databases;

public sealed class SqlIdentifierTests
{
    [Theory]
    [InlineData("fleet")]
    [InlineData("fleet-db")]
    public void Accepts_plain_lower_case_names(string name) => SqlIdentifier.Validate(name).ShouldBe(name);

    [Theory]
    [InlineData("")]
    [InlineData("Fleet")]
    [InlineData("fleet]; DROP DATABASE master;--")]
    [InlineData("1fleet")]
    public void Rejects_names_that_are_not_plain_identifiers(string name) =>
        Should.Throw<ArgumentException>(() => SqlIdentifier.Validate(name));
}
