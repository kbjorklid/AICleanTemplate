using AICleanTemplate.ArchitectureTests.Helpers;
using FluentAssertions;
using NetArchTest.Rules;

namespace AICleanTemplate.ArchitectureTests;

public class DomainTests
{
    [Fact]
    public void Core_ShouldNotHaveExternalDependencies()
    {
        TestResult result = TypesIn.CoreLayer
            .ShouldNot()
            .HaveDependencyOnAny(
                "Microsoft.EntityFrameworkCore",
                "System.Data",
                "Newtonsoft.Json",
                "Microsoft.AspNetCore",
                "Dapper",
                "System.Net.Http")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            because: "Core layer should not have external dependencies to maintain domain purity");
    }

    [Fact]
    public void DomainEvents_ShouldResideInCoreNamespace()
    {
        TestResult result = TypesNotIn.CoreLayer
            .ShouldNot()
            .HaveConcreteClassesWithNameEndingWith("DomainEvent")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            because: "Domain events should reside in the Core layer");
    }

    [Fact]
    public void DomainServices_ShouldResideInCoreNamespace()
    {
        TestResult result = TypesNotIn.CoreLayer
            .ShouldNot()
            .HaveConcreteClassesWithNameEndingWith("DomainService")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            because: "Domain services should reside in the Core layer");
    }

    [Fact]
    public void RepositoryInterfaces_ShouldResideInCoreNamespace()
    {
        TestResult result = TypesNotIn.CoreLayer
            .ShouldNot()
            .HaveInterfacesWithNameEndingWith("Repository")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            because: "Repository interfaces should be defined in the Core layer");
    }
    
}
