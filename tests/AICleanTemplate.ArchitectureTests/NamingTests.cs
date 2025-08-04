using AICleanTemplate.ArchitectureTests.Helpers;
using FluentAssertions;
using NetArchTest.Rules;

namespace AICleanTemplate.ArchitectureTests;

public class NamingTests
{
    [Fact]
    public void Interfaces_ShouldStartWithI()
    {
        TestResult result = Types.InCurrentDomain()
            .That()
            .AreInterfaces()
            .Should()
            .HaveNameStartingWith("I")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            because: "All interfaces should start with 'I' by convention");
    }

    [Fact]
    public void Controllers_ShouldHaveControllerSuffix()
    {
        TestResult result = TypesIn.PresentationLayer
            .That()
            .Inherit(typeof(Microsoft.AspNetCore.Mvc.ControllerBase))
            .Should()
            .HaveNameEndingWith("Controller")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            because: "All controllers should have 'Controller' suffix");
    }

    [Fact]
    public void Exceptions_ShouldHaveExceptionSuffix()
    {
        TestResult result = Types.InCurrentDomain()
            .That()
            .Inherit(typeof(Exception))
            .Should()
            .HaveNameEndingWith("Exception")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            because: "Exception classes should end with 'Exception'");
    }


}
