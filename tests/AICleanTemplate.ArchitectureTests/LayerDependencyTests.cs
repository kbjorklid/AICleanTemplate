using AICleanTemplate.ArchitectureTests.Helpers;
using FluentAssertions;
using NetArchTest.Rules;

namespace AICleanTemplate.ArchitectureTests;

public class LayerDependencyTests
{
    [Fact]
    public void Core_ShouldNotDependOnOtherLayers()
    {
        TestResult result = TypesIn.CoreLayer
            .ShouldNot()
            .HaveDependencyOnApplicationLayer()
            .Or()
            .HaveDependencyOnInfrastructureLayer()
            .Or()
            .HaveDependencyOnPresentationLayer()
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            because: "Core layer should not depend on any other layers to maintain Clean Architecture");
    }

    [Fact]
    public void Application_ShouldNotDependOnInfrastructureOrPresentation()
    {
        TestResult result = TypesIn.ApplicationLayer
            .ShouldNot()
            .HaveDependencyOnInfrastructureLayer()
            .Or()
            .HaveDependencyOnPresentationLayer()
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            because: "Application layer should only depend on Core layer to maintain Clean Architecture");
    }

    [Fact]
    public void Infrastructure_ShouldNotDependOnPresentation()
    {
        TestResult result = TypesIn.InfrastructureLayer
            .ShouldNot()
            .HaveDependencyOnPresentationLayer()
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            because: "Infrastructure layer should not depend on Presentation layer");
    }

    [Fact]
    public void SharedKernel_ShouldNotDependOnAnyOtherProject()
    {
        TestResult result = TypesIn.SharedKernel
            .ShouldNot()
            .HaveDependencyOnPresentationLayer()
            .Or()
            .HaveDependencyOnInfrastructureLayer()
            .Or()
            .HaveDependencyOnCoreLayer()
            .Or()
            .HaveDependencyOnApplicationLayer()
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            because: "SharedKernel should be completely independent and not reference any other projects");
    }
}
