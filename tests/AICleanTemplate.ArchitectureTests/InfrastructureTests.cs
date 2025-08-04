using AICleanTemplate.ArchitectureTests.Helpers;
using FluentAssertions;
using NetArchTest.Rules;

namespace AICleanTemplate.ArchitectureTests;

public class InfrastructureTests
{
    [Fact]
    public void RepositoryImplementations_ShouldResideInInfrastructure()
    {
        TestResult result = TypesNotIn.InfrastructureLayer
            .ShouldNot()
            .HaveConcreteClassesWithNameEndingWith("Repository")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            because: "Repository implementations should be in the Infrastructure layer");
    }

    [Fact]
    public void AdapterImplementations_ShouldResideInInfrastructure()
    {
        TestResult result = TypesNotIn.InfrastructureLayer
            .ShouldNot()
            .HaveConcreteClassesWithNameEndingWith("Adapter")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            because: "Adapter implementations should be in the Infrastructure layer");
    }

    [Fact]
    public void DbContext_ShouldResideInInfrastructure()
    {
        TestResult result = TypesNotIn.InfrastructureLayer
            .ShouldNot()
            .HaveNameEndingWith("DbContext")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            because: "Database contexts should be in the Infrastructure layer");
    }

    [Fact]
    public void ExternalServiceClients_ShouldResideInInfrastructure()
    {
        TestResult result = TypesNotIn.InfrastructureLayer
            .ShouldNot()
            .HaveClassesWithNameEndingWith("Client")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            because: "External service clients should be in the Infrastructure layer");
    }

    [Fact]
    public void DatabaseAccess_ShouldOnlyBeInInfrastructureLayer()
    {
        TestResult result = TypesNotIn.InfrastructureLayer
            .ShouldNot()
            .HaveDependencyOnAny(
                "System.Data.SqlClient",
                "Microsoft.Data.SqlClient",
                "Npgsql",
                "MySql.Data")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            because: "Handlers should not directly access database, use repositories instead");
    }


}
