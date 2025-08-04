using AICleanTemplate.ArchitectureTests.Helpers;
using FluentAssertions;
using NetArchTest.Rules;

namespace AICleanTemplate.ArchitectureTests;

public class PresentationTests
{
    [Fact]
    public void Controllers_ShouldNotHaveBusinessLogic()
    {
        TestResult result = TypesIn.PresentationLayer
            .That()
            .Inherit(typeof(Microsoft.AspNetCore.Mvc.ControllerBase))
            .ShouldNot()
            .HaveDependencyOn("AICleanTemplate.Core")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            because: "Controllers should not directly reference Core/Domain layer");
    }

    [Fact]
    public void Controllers_ShouldResideInPresentationNamespace()
    {
        TestResult result = TypesNotIn.PresentationLayer
            .ShouldNot()
            .Inherit(typeof(Microsoft.AspNetCore.Mvc.ControllerBase))
            .And()
            .BeAbstract()
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            because: "All controllers should be in the Presentation layer");
    }

    [Fact]
    public void Presentation_ShouldNotContainBusinessRules()
    {
        TestResult result = TypesIn.PresentationLayer
            .Should()
            .NotHaveNameEndingWith("Service")
            .And()
            .NotHaveNameEndingWith("Repository")
            .And()
            .NotHaveNameEndingWith("Handler")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            because: "Presentation layer should not contain business logic classes");
    }

    [Fact]
    public void Middleware_ShouldResideInPresentationNamespace()
    {
        TestResult result = TypesNotIn.PresentationLayer
            .ShouldNot()
            .HaveClassesWithNameEndingWith("Middleware")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            because: "Custom middleware should be in the Presentation layer");
    }
}
