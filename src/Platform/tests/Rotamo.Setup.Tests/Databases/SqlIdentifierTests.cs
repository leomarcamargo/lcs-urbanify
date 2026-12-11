using Rotamo.Setup.Databases;
using Shouldly;

namespace Rotamo.Setup.Tests.Databases;

public sealed class SqlIdentifierTests
{
    [Theory]
    [InlineData("fleet")]
    [InlineData("fleet-db")]
    public void Validate_WhenTheNameIsPlainLowerCase_ShouldAcceptIt(string name) => SqlIdentifier.Validate(name).ShouldBe(name);

    [Theory]
    [InlineData("")]
    [InlineData("Fleet")]
    [InlineData("fleet]; DROP DATABASE master;--")]
    [InlineData("1fleet")]
    public void Validate_WhenTheNameIsNotAPlainIdentifier_ShouldThrow(string name) =>
        Should.Throw<ArgumentException>(() => SqlIdentifier.Validate(name));
}
